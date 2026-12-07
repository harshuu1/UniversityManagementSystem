namespace Interfaces;

public interface ITwoFactorProvider
{
    string ProviderName { get; }

    Task<string> RegisterUserAsync(string email, string phone, string countryCode = "91");
    string GenerateQrCodeUrl(string email, string plainSecret);
    string DecryptAndNormalise(string secretOrEncrypted);
    Task SendOtpAsync(string phone, string channel);
    Task<bool> VerifyTotpAsync(string encryptedSecret, string token, int? userId = null);
    Task<bool> VerifySmsOtpAsync(string phone, string otp);
    Task<bool> VerifyTotpForSetupAsync(string encryptedSecret, string token);
    Task DeleteUserAsync(string providerUserId);
}
