using Application.Modules.Auth.Queries;
using Dapper;
using DTOs.Auth;
using Entities.Models.AppUser;
using Entities.Models.PasswordPolicy;
using Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using static DapperDB.DapperDbContext;

namespace Repositories;

public class AuthRepository(
    DbContext context,
    IOptions<JwtSettings> jwtSettings,
    IPasswordHasher<AppUserModel> passwordHasher) : IAuth
{
    private readonly DbContext _context = context;
    private readonly JwtSettings _jwtSettings = jwtSettings.Value;
    private readonly IPasswordHasher<AppUserModel> _passwordHasher = passwordHasher;

    // Session

    public async Task<bool> ValidateSessionAsync(Guid sessionId)
    {
        using var con = _context.CreateConnection();
        var count = await con.ExecuteScalarAsync<int>(
            AuthSqlQueries.ValidateSession,
            new { SessionId = sessionId, CurrentTime = DateTime.UtcNow });
        return count > 0;
    }

    public async Task<UserSessionModel> GetSessionByIdAsync(Guid sessionId)
    {
        using var con = _context.CreateConnection();
        return await con.QueryFirstOrDefaultAsync<UserSessionModel>(
            AuthSqlQueries.GetActiveSession,
            new { SessionId = sessionId }) ?? new UserSessionModel();
    }

    public async Task<AppUserModel> GetUserByIdForRenewToken(int id)
        => await GetUserByIdAsync(id);

    // Password Expiry

    public async Task<bool> IsPasswordExpired(int userId)
    {
        using var con = _context.CreateConnection();

        var policy = await con.QueryFirstOrDefaultAsync<PasswordPolicyModel>(
            AuthSqlQueries.GetLatestPasswordPolicyFull);

        if (policy == null || policy.Duration <= 0)
            return false;

        var user = await con.QueryFirstOrDefaultAsync<AppUserModel>(
            AuthSqlQueries.GetLastPasswordChangedDate,
            new { UserId = userId });

        if (user == null)
            return false;

        var passwordDate = user.LastPasswordChanged ?? (user.CREATEDDATE != default ? user.CREATEDDATE : (DateTime?)null);
        if (!passwordDate.HasValue)
            return false;

        return DateTime.UtcNow > passwordDate.Value.AddDays(policy.Duration);
    }

    // JWT

    public Task<string> GenerateJwtToken(AppUserModel user, bool isPasswordExpired)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key ?? string.Empty));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.ID.ToString()),
            new Claim("email",           user.Email      ?? ""),
            new Claim("firstName",       user.FirstName  ?? ""),
            new Claim("lastName",        user.LastName   ?? ""),
            new Claim("phoneNo",         user.PhoneNo    ?? ""),
            new Claim("roleId",          user.RoleId?.ToString() ?? "0"),
            new Claim("plantId",         user.PlantId?.ToString() ?? ""),
            new Claim("isAdministrator", user.IsAdministrator.ToString().ToLower()),
            new Claim("PasswordExpired", isPasswordExpired.ToString().ToLower()),
            new Claim("jti",             Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpiryInMinutes),
            signingCredentials: credentials);

        return Task.FromResult(new JwtSecurityTokenHandler().WriteToken(token));
    }

    // Authenticate (Login)

    public async Task<AuthDTO> AuthenticateUser(string email, string password, bool rememberMe)
    {
        using var con = _context.CreateConnection();

        var user = await con.QueryFirstOrDefaultAsync<AppUserModel>(
            AuthSqlQueries.GetUserByEmailWithRole,
            new { Email = email });

        if (user == null)
            throw new UnauthorizedAccessException("The email address you entered is incorrect.");

        if (string.IsNullOrEmpty(user.Password))
            throw new UnauthorizedAccessException("User has no password set.");

        if (user.LoginStatus != null && user.LoginStatus.StartsWith("ERROR", StringComparison.OrdinalIgnoreCase))
            throw new UnauthorizedAccessException(user.LoginStatus[5..].TrimStart(':', ' '));

        // Role-based authorization is enforced per route via MenuPermission & FormPermission

        if (_passwordHasher.VerifyHashedPassword(user, user.Password, password) == PasswordVerificationResult.Failed)
            throw new UnauthorizedAccessException("The password you entered is incorrect.");

        bool isExpired = await IsPasswordExpired(user.ID);

        if (user.IsTwoFactorEnabled)
        {
            return new AuthDTO
            {
                ID = user.ID,
                Email = user.Email,
                PhoneNo = user.PhoneNo,
                IsTwoFactorRequired = true
            };
        }

        var token = await GenerateJwtToken(user, isExpired);

        return new AuthDTO
        {
            ID = user.ID,
            FirstName = user.FirstName,
            LastName = user.LastName,
            PhoneNo = user.PhoneNo,
            Email = user.Email,
            RoleId = user.RoleId ?? 0,
            Token = token,
            IsPasswordExpired = isExpired,
            IsFirstPasswordChange = user.IsFirstPasswordChange ?? false,
            IsTwoFactorRequired = false
        };
    }

    // Change Password

    public async Task<string> ChangePasswordAsync(int userId, string newPassword, bool isAdminChange)
    {
        using var connection = _context.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();

        try
        {
            var user = await connection.QueryFirstOrDefaultAsync<AppUserModel>(
                AuthSqlQueries.GetUserById,
                new { UserId = userId },
                transaction)
                ?? throw new ValidationException("User not found.");

            int lastPasswordsCount = await connection.QueryFirstOrDefaultAsync<int>(
                AuthSqlQueries.GetLatestPasswordPolicy,
                transaction: transaction);

            var hashedNew = _passwordHasher.HashPassword(user, newPassword);
            var oldPasswords = await connection.QueryAsync<string>(
                AuthSqlQueries.GetLastPasswordHistory,
                new { UserId = userId, LastPasswordsCount = lastPasswordsCount },
                transaction: transaction);

            if (oldPasswords.Append(user.Password).Any(h =>
                _passwordHasher.VerifyHashedPassword(user, h, newPassword) != PasswordVerificationResult.Failed))
            {
                throw new ValidationException(
                    $"You cannot reuse any of your last {lastPasswordsCount} passwords.");
            }

            await connection.ExecuteAsync(
                AuthSqlQueries.InsertPasswordHistory,
                new { UserId = userId, OldPassword = user.Password },
                transaction: transaction);

            await connection.ExecuteAsync(
                AuthSqlQueries.UpdateUserPassword,
                new
                {
                    Password = hashedNew,
                    UserId = userId,
                    ClearFirstPasswordChange = (user.IsFirstPasswordChange == true) ? 1 : 0
                },
                transaction: transaction);

            await connection.ExecuteAsync(
                AuthSqlQueries.DeleteUserSessionsByUserId,
                new { UserId = userId },
                transaction: transaction);

            transaction.Commit();

            return isAdminChange
                ? "Password updated successfully. All active sessions have been logged out."
                : "Password updated successfully.";
        }
        catch
        {
            transaction.Rollback();
            throw new ValidationException("Password update failed.");
        }
    }

    // User DB helper (shared)

    public async Task<AppUserModel> GetUserByIdAsync(int id)
    {
        using var con = _context.CreateConnection();
        return await con.QueryFirstOrDefaultAsync<AppUserModel>(
            AuthSqlQueries.GetUserById,
            new { UserId = id })
            ?? throw new Exception("User not found.");
    }

    // Session CRUD

    public async Task<UserSessionModel> CreateSessionAsync(CreateSessionParam p)
    {
        var id = Guid.NewGuid();
        using var con = _context.CreateConnection();

        await con.ExecuteAsync(AuthSqlQueries.InsertUserSession, new
        {
            SessionId = id,
            p.UserId,
            p.JwtToken,
            CreatedDate = DateTime.UtcNow,
            p.ExpiryDate,
            p.RememberMe,
            p.IpAddress,
            p.UserAgent,
            IsActive = true,
            LastAccessedDate = DateTime.UtcNow
        });

        return await GetSessionByIdAsync(id);
    }

    public async Task<bool> UpdateTokenAsync(Guid id, string token)
    {
        using var con = _context.CreateConnection();
        return await con.ExecuteAsync(
            AuthSqlQueries.UpdateSessionTokenAndLastAccess,
            new { SessionId = id, JwtToken = token, CurrentTime = DateTime.UtcNow }) > 0;
    }

    public async Task<bool> InvalidateSessionAsync(Guid id)
    {
        using var con = _context.CreateConnection();
        return await con.ExecuteAsync(
            AuthSqlQueries.DeactivateSessionById,
            new { SessionId = id }) > 0;
    }

    public async Task<bool> InvalidateAllUserSessionsAsync(int userId)
    {
        using var con = _context.CreateConnection();
        return await con.ExecuteAsync(
            AuthSqlQueries.DeactivateAllSessionsByUser,
            new { UserId = userId }) > 0;
    }

    public async Task UpdateLastAccessedAsync(Guid id)
    {
        using var con = _context.CreateConnection();
        await con.ExecuteAsync(
            AuthSqlQueries.UpdateSessionLastAccessed,
            new { SessionId = id, CurrentTime = DateTime.UtcNow });
    }

    public async Task CleanupExpiredSessionsAsync()
    {
        using var con = _context.CreateConnection();
        await con.ExecuteAsync(
            AuthSqlQueries.DeleteExpiredOrInactiveSessions,
            new { CurrentTime = DateTime.UtcNow });
    }
}