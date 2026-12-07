using DTOs.Auth2faDTO;
using Entities.Models.AppUser;

namespace Interfaces;

public interface IAuth2FA
{
    // User
    Task<AppUserModel> GetUserByIdAsync(int userId);

    // 2FA Status
    Task<TwoFactorStatusDTO> Get2FAStatusAsync(int userId);

    // 2FA Setup
    Task UpdateTwoFactorSetupAsync(int userId, string totpSecret, string? email, string? phone);
    Task ConfirmTwoFactorAsync(int userId);
    Task DisableTwoFactorAsync(int userId);
    Task<string?> GetTotpSecretAsync(int userId);

    // OTP Lockout
    Task<(int FailedAttempts, DateTime? LockedUntil)> GetOtpLockoutAsync(int userId);
    Task SetOtpLockoutAsync(int userId, int failedAttempts, DateTime? lockedUntil);
    Task ResetOtpLockoutAsync(int userId);

    // Setup Lockout
    Task<(int FailedAttempts, DateTime? LockedUntil)> GetSetupLockoutAsync(int userId);
    Task SetSetupLockoutAsync(int userId, int failedAttempts, DateTime? lockedUntil);
    Task ResetSetupLockoutAsync(int userId);

    // OTP Codes (DB-backed — Google / Microsoft providers only)
    Task SaveOtpAsync(int userId, string recipient, string codeHash, string channel, DateTime expiresAt);
    Task<OtpCodeRow?> GetLatestOtpAsync(string recipient);
    Task MarkOtpUsedAsync(int id);
    Task DeleteExpiredOtpsAsync(DateTime before);
}
