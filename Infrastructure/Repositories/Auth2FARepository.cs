using Application.Modules.Auth.Queries;
using Dapper;
using DTOs.Auth2faDTO;
using Entities.Models.AppUser;
using Interfaces;
using static DapperDB.DapperDbContext;

namespace Repositories;

public class Auth2FARepository(DbContext context) : IAuth2FA
{
    private readonly DbContext _context = context;

    // User

    public async Task<AppUserModel> GetUserByIdAsync(int id)
    {
        using var con = _context.CreateConnection();
        return await con.QueryFirstOrDefaultAsync<AppUserModel>(
            AuthSqlQueries.GetUserById,
            new { UserId = id })
            ?? throw new Exception("User not found.");
    }

    // 2FA Status

    public async Task<TwoFactorStatusDTO> Get2FAStatusAsync(int userId)
    {
        var user = await GetUserByIdAsync(userId);
        return new TwoFactorStatusDTO(
            user.IsTwoFactorEnabled,
            user.TwoFactorVerified,
            !string.IsNullOrEmpty(user.TotpSecretEncrypted),
            user.TwoFactorEmail,
            user.TwoFactorPhone);
    }

    // 2FA Setup

    public async Task UpdateTwoFactorSetupAsync(int userId, string totpSecret, string? email, string? phone)
    {
        using var con = _context.CreateConnection();
        await con.ExecuteAsync(
            Auth2FASqlQueries.UpdateTwoFactorSetup,
            new { UserId = userId, TotpSecretEncrypted = totpSecret, TwoFactorEmail = email, TwoFactorPhone = phone });
    }

    public async Task ConfirmTwoFactorAsync(int userId)
    {
        using var con = _context.CreateConnection();
        await con.ExecuteAsync(
            Auth2FASqlQueries.ConfirmTwoFactor,
            new { UserId = userId });
    }

    public async Task DisableTwoFactorAsync(int userId)
    {
        using var con = _context.CreateConnection();
        await con.ExecuteAsync(
            Auth2FASqlQueries.DisableTwoFactor,
            new { UserId = userId });
    }

    public async Task<string?> GetTotpSecretAsync(int userId)
    {
        using var con = _context.CreateConnection();
        return await con.QueryFirstOrDefaultAsync<string?>(
            Auth2FASqlQueries.GetTotpSecret,
            new { UserId = userId });
    }

    // OTP Lockout

    public async Task<(int FailedAttempts, DateTime? LockedUntil)> GetOtpLockoutAsync(int userId)
    {
        using var con = _context.CreateConnection();
        var result = await con.QueryFirstOrDefaultAsync<(int FailedOtpAttempts, DateTime? OtpLockedUntil)>(
            Auth2FASqlQueries.GetOtpLockout,
            new { UserId = userId });
        return (result.FailedOtpAttempts, result.OtpLockedUntil);
    }

    public async Task SetOtpLockoutAsync(int userId, int failedAttempts, DateTime? lockedUntil)
    {
        using var con = _context.CreateConnection();
        await con.ExecuteAsync(
            Auth2FASqlQueries.SetOtpLockout,
            new { UserId = userId, FailedAttempts = failedAttempts, LockedUntil = lockedUntil });
    }

    public async Task ResetOtpLockoutAsync(int userId)
    {
        using var con = _context.CreateConnection();
        await con.ExecuteAsync(
            Auth2FASqlQueries.ResetOtpLockout,
            new { UserId = userId });
    }

    // Setup Lockout

    public async Task<(int FailedAttempts, DateTime? LockedUntil)> GetSetupLockoutAsync(int userId)
    {
        using var con = _context.CreateConnection();
        var (FailedSetupAttempts, SetupLockedUntil) = await con.QueryFirstOrDefaultAsync<(int FailedSetupAttempts, DateTime? SetupLockedUntil)>(
            Auth2FASqlQueries.GetSetupLockout,
            new { UserId = userId });
        return (FailedSetupAttempts, SetupLockedUntil);
    }

    public async Task SetSetupLockoutAsync(int userId, int failedAttempts, DateTime? lockedUntil)
    {
        using var con = _context.CreateConnection();
        await con.ExecuteAsync(
            Auth2FASqlQueries.SetSetupLockout,
            new { UserId = userId, FailedAttempts = failedAttempts, LockedUntil = lockedUntil });
    }

    public async Task ResetSetupLockoutAsync(int userId)
    {
        using var con = _context.CreateConnection();
        await con.ExecuteAsync(
            Auth2FASqlQueries.ResetSetupLockout,
            new { UserId = userId });
    }

    // OTP Codes (DB-backed — Google / Microsoft providers only)

    public async Task SaveOtpAsync(int userId, string recipient, string codeHash, string channel, DateTime expiresAt)
    {
        using var con = _context.CreateConnection();
        con.Open();
        using var tx = con.BeginTransaction();

        await con.ExecuteAsync(
            Auth2FASqlQueries.InvalidatePreviousOtp,
            new { UserId = userId, Now = DateTime.UtcNow },
            tx);

        await con.ExecuteAsync(
            Auth2FASqlQueries.InsertOtp,
            new { UserId = userId, Recipient = recipient, CodeHash = codeHash, Channel = channel, ExpiresAt = expiresAt },
            tx);

        tx.Commit();
    }

    public async Task<OtpCodeRow?> GetLatestOtpAsync(string recipient)
    {
        using var con = _context.CreateConnection();
        return await con.QueryFirstOrDefaultAsync<OtpCodeRow>(
            Auth2FASqlQueries.GetLatestOtp,
            new { Recipient = recipient, Now = DateTime.UtcNow });
    }

    public async Task MarkOtpUsedAsync(int id)
    {
        using var con = _context.CreateConnection();
        await con.ExecuteAsync(
            Auth2FASqlQueries.MarkOtpUsed,
            new { Id = id });
    }

    public async Task DeleteExpiredOtpsAsync(DateTime before)
    {
        using var con = _context.CreateConnection();
        await con.ExecuteAsync(
            Auth2FASqlQueries.DeleteExpiredOtps,
            new { Before = before });
    }
}