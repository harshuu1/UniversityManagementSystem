using DTOs.Auth;
using Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;
using Services;
using static Application.Modules.Auth.Commands.Auth2FACommands;

namespace Application.Modules.Auth.Handler;

public class VerifyLoginOtpCommandHandler(
    ITwoFactorProvider twoFactorProvider,
    TotpAttemptTracker attemptTracker,
    IAuth auth,
    IAuth2FA auth2FA,
    ILogger<VerifyLoginOtpCommandHandler> logger,
    DbOtpDeliveryService? dbOtpService = null)
    : IRequestHandler<VerifyLoginOtpCommand, AuthDTO>
{
    public async Task<AuthDTO> Handle(VerifyLoginOtpCommand command, CancellationToken ct)
    {
        var req = command.Request;
        var user = await auth2FA.GetUserByIdAsync(req.UserId);

        // Lockout check
        if (await attemptTracker.IsLockedOutAsync(user.ID))
            throw new TotpLockoutException(
                await attemptTracker.GetLockoutSecondsRemainingAsync(user.ID));

        bool isValid = false;
        var method = req.Method?.Trim().ToLowerInvariant() ?? "sms";

        // Email OTP
        if (method == "email")
        {
            var emailTarget = user.Email;
            if (!string.IsNullOrWhiteSpace(emailTarget) && dbOtpService != null)
            {
                isValid = await dbOtpService.VerifyOtpAsync(emailTarget, req.Otp);
                logger.LogInformation(
                    "[2FA] Email OTP verify for user {Id} target={Email} result={Result}",
                    user.ID, emailTarget, isValid);
            }
        }
        // TOTP (authenticator app)
        else if (method == "authenticator" || method == "totp"
            || (!string.IsNullOrEmpty(user.TotpSecretEncrypted) && method != "sms" && method != "call"))
        {
            if (!string.IsNullOrEmpty(user.TotpSecretEncrypted))
            {
                try
                {
                    isValid = await twoFactorProvider.VerifyTotpAsync(
                        user.TotpSecretEncrypted, req.Otp, user.ID);
                }
                catch (TotpLockoutException) { throw; }
                catch (Exception ex)
                {
                    logger.LogError(ex, "[2FA] TOTP error for user {Id}", user.ID);
                }
            }
        }
        // SMS / Call OTP
        else
        {
            if (!string.IsNullOrEmpty(user.PhoneNo))
            {
                if (!user.PhoneNo.StartsWith("+"))
                    throw new InvalidOperationException(
                        "Phone must be E.164 format (e.g. +91XXXXXXXXXX).");

                isValid = await twoFactorProvider.VerifySmsOtpAsync(
                    user.PhoneNo, req.Otp);
            }
        }

        // Failed
        if (!isValid)
        {
            // Only record failure for email and SMS — TOTP records internally in TotpBase
            if (method == "email" || method == "sms" || method == "call")
            {
                await attemptTracker.RecordFailureAsync(user.ID);
            }

            if (await attemptTracker.IsLockedOutAsync(user.ID))
                throw new TotpLockoutException(
                    await attemptTracker.GetLockoutSecondsRemainingAsync(user.ID));

            var failCount = await attemptTracker.GetFailedAttemptCountAsync(user.ID);
            var attemptsLeft = TotpAttemptTracker.MaxFailedAttempts - failCount;
            var msg = attemptsLeft <= 1
                ? "Invalid OTP. 1 attempt remaining before lockout."
                : $"Invalid OTP. {attemptsLeft} attempts remaining.";

            throw new UnauthorizedAccessException(msg);
        }

        // Success
        bool isExpired = await auth.IsPasswordExpired(user.ID);
        var token = await auth.GenerateJwtToken(user, isExpired);

        return new AuthDTO
        {
            ID = user.ID,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            PhoneNo = user.PhoneNo,
            RoleId = user.RoleId ?? 0,
            Token = token,
            IsPasswordExpired = isExpired,
            IsFirstPasswordChange = user.IsFirstPasswordChange ?? false,
            IsTwoFactorRequired = false
        };
    }
}