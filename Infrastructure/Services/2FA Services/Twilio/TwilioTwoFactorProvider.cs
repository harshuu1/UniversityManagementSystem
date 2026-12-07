using Interfaces;
using Microsoft.Extensions.Logging;

namespace Services;

/// <summary>
/// Twilio 2FA provider.
/// TOTP logic → inherited from <see cref="TotpBase"/> (RFC 6238, shared).
/// OTP send / verify → delegated to <see cref="TwilioOtpDeliveryService"/> (Twilio Verify API).
/// </summary>
public sealed class TwilioTwoFactorProvider(
    TotpSecretProtector secretProtector,
    TotpReplayPreventer replayPreventer,
    TotpAttemptTracker attemptTracker,
    TwilioOtpDeliveryService otpDelivery,
    ILogger<TwilioTwoFactorProvider> logger) : TotpBase(secretProtector, replayPreventer, attemptTracker, logger), ITwoFactorProvider
{
    private readonly IOtpDeliveryService _otp = otpDelivery;

    public string ProviderName => "Twilio";

    public Task SendOtpAsync(string phone, string channel = "sms")
        => _otp.SendOtpAsync(phone, channel);

    public Task<bool> VerifySmsOtpAsync(string phone, string otp)
        => _otp.VerifyOtpAsync(phone, otp);

    public Task DeleteUserAsync(string providerUserId)
        => Task.CompletedTask; // Twilio cleans up automatically after verification
}