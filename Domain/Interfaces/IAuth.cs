using DTOs.Auth;
using Entities.Models.AppUser;

namespace Interfaces;

public interface IAuth
{
    // Login
    Task<AuthDTO> AuthenticateUser(string email, string password, bool rememberMe);

    // JWT
    Task<string> GenerateJwtToken(AppUserModel user, bool isPasswordExpired);
    Task<bool> IsPasswordExpired(int userId);
    Task<string> ChangePasswordAsync(int userId, string newPassword, bool isAdminChange);

    // User
    Task<AppUserModel> GetUserByIdAsync(int userId);
    Task<AppUserModel> GetUserByIdForRenewToken(int id);

    // Session
    Task<UserSessionModel> CreateSessionAsync(CreateSessionParam createSessionParam);
    Task<UserSessionModel> GetSessionByIdAsync(Guid sessionId);
    Task<bool> ValidateSessionAsync(Guid sessionId);
    Task<bool> UpdateTokenAsync(Guid sessionId, string newJwtToken);
    Task<bool> InvalidateSessionAsync(Guid sessionId);
    Task<bool> InvalidateAllUserSessionsAsync(int userId);
    Task UpdateLastAccessedAsync(Guid sessionId);
    Task CleanupExpiredSessionsAsync();
}