namespace DTOs.Auth2faDTO;

public class VerifyOtpRequest
{
    public int UserId { get; set; }
    public string Otp { get; set; } = "";
    public bool RememberMe { get; set; }
    public string Method { get; set; } = "sms";
}

public class ResendOtpRequest
{
    public int UserId { get; set; }
    public string Channel { get; set; } = "sms";
    public bool Success { get; set; }
    public int RetryAfterSeconds { get; set; }
    public string? Message { get; set; }
}

public class SendOtpRequest
{
    public int UserId { get; set; }
    public string Method { get; set; } = "sms";
}

public class Enable2FARequest
{
    public int UserId { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string Mode { get; set; } = "otp";
}

public class Disable2FARequest
{
    public int UserId { get; set; }
}

public class Verify2FARequest
{
    public int UserId { get; set; }
    /// <summary>SMS OTP sent to TwoFactorPhone during setup.</summary>
    public string? SmsOtp { get; set; }
    /// <summary>TOTP code from authenticator app (scanned QR code).</summary>
    public string? TotpToken { get; set; }
    public string? Mode { get; set; }
}
public sealed record TwoFactorStatusDTO(
    bool IsTwoFactorEnabled,
    bool TwoFactorVerified,
    bool HasTotpConfigured,
    string? TwoFactorEmail,
    string? TwoFactorPhone);
public record Verify2FASetupResult(
    bool Success,
    bool IsLocked,
    int? LockedSeconds,
    int? AttemptsRemaining,
    string? Message = null)
{
    public static Verify2FASetupResult Ok()
        => new(true, false, null, null);

    public static Verify2FASetupResult Failed(int remaining)
        => new(false, false, null, remaining);

    /// <summary>15-minute DB lockout triggered.</summary>
    public static Verify2FASetupResult Locked(int seconds)
        => new(false, true, seconds, 0,
               $"Too many failed attempts. Please try again in {Math.Ceiling(seconds / 60.0)} minute(s).");
}
public record ResendSetupOtpRequest(int UserId, string? Channel);
public record CheckLockoutRequest(int UserId);
public record OtpCodeRow(
    int Id,
    int UserId,
    string Recipient,
    string CodeHash,
    string Channel,
    DateTime ExpiresAt,
    bool IsUsed);