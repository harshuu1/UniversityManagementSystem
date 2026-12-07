using Application.Modules.Auth.Commands;
using Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;
using Services;

namespace Application.Modules.Auth.Handler;

public class ResendOtpCommandHandler(
    ITwoFactorProvider twoFactorProvider,
    IAuth2FA auth2FA,
    SetupResendCooldownCache cooldown,
    SmsProviderBackoffCache smsBackoff,
    ILogger<ResendOtpCommandHandler> logger,
    TotpAttemptTracker attemptTracker,
    DbOtpDeliveryService? dbOtpService = null)
    : IRequestHandler<Auth2FACommands.ResendOtpCommand>
{
    public async Task Handle(Auth2FACommands.ResendOtpCommand command, CancellationToken ct)
    {
        if (command.UserId <= 0)
            throw new ApplicationException("Invalid user ID.");

        // ── LOGIN LOCKOUT CHECK ──────────────────────────────────────────
        if (await attemptTracker.IsLockedOutAsync(command.UserId))
        {
            var secs = await attemptTracker.GetLockoutSecondsRemainingAsync(command.UserId);
            throw new TotpLockoutException(secs);
        }
        // Skip TOTP / Authenticator
        if (command.Channel.Equals("totp", StringComparison.OrdinalIgnoreCase) ||
            command.Channel.Equals("authenticator", StringComparison.OrdinalIgnoreCase))
            return;

        // Cooldown check
        var wait = cooldown.GetCooldownRemaining(command.UserId);
        if (wait > 0)
            throw new ApplicationException($"Please wait {wait} seconds before requesting a new code.");

        var user = await auth2FA.GetUserByIdAsync(command.UserId)
                   ?? throw new ApplicationException("User not found.");

        var isEmailChannel = command.Channel.Equals("email", StringComparison.OrdinalIgnoreCase);

        if (isEmailChannel)
        {
            if (dbOtpService == null)
                throw new ApplicationException("Email service not available.");

            if (string.IsNullOrWhiteSpace(user.Email))
                throw new ApplicationException("No email configured.");

            dbOtpService.RegisterUserId(command.UserId, user.Email);
            dbOtpService.RegisterUserEmail(command.UserId, user.Email);
            dbOtpService.RegisterUserName(command.UserId, $"{user.FirstName} {user.LastName}");

            try
            {
                await dbOtpService.SendOtpAsync(user.Email, "email");
                cooldown.SetCooldown(command.UserId);
            }
            catch (Exception ex)
            {
                cooldown.SetCooldown(command.UserId);
                logger.LogError(ex, "Email OTP send failed for user {UserId}", command.UserId);
                throw new ApplicationException("Failed to send email verification code.");
            }

            return;
        }

        // SMS FLOW
        if (string.IsNullOrWhiteSpace(user.PhoneNo))
            throw new ApplicationException("No phone number configured.");

        if (!user.PhoneNo.StartsWith("+"))
            throw new ApplicationException("Invalid phone number format.");

        if (smsBackoff.IsBackedOff(user.PhoneNo))
        {
            var secs = smsBackoff.GetSecondsRemaining(user.PhoneNo);
            cooldown.SetCooldown(command.UserId);
            throw new ApplicationException($"SMS temporarily unavailable. Try again in {secs}s.");
        }

        dbOtpService?.RegisterUserId(command.UserId, user.PhoneNo);
        dbOtpService?.RegisterUserEmail(command.UserId, user.Email ?? "");
        dbOtpService?.RegisterUserName(command.UserId, $"{user.FirstName} {user.LastName}");

        try
        {
            await twoFactorProvider.SendOtpAsync(user.PhoneNo, command.Channel);
            cooldown.SetCooldown(command.UserId);
        }
        catch (Twilio.Exceptions.ApiException ex)
        {
            cooldown.SetCooldown(command.UserId);

            switch (ex.Code)
            {
                case 60203:
                    smsBackoff.SetBackoff(user.PhoneNo, 5);
                    throw new ApplicationException("SMS limit reached. Try again later.");

                case 60200:
                    throw new ApplicationException("Invalid phone number.");

                case 60212:
                    throw new ApplicationException("Too many requests. Try again later.");

                default:
                    logger.LogError(ex, "Twilio error for user {UserId}", command.UserId);
                    throw new ApplicationException("Failed to send verification code.");
            }
        }
        catch (Exception ex)
        {
            cooldown.SetCooldown(command.UserId);
            logger.LogError(ex, "Unexpected error for user {UserId}", command.UserId);
            throw new ApplicationException("Failed to send verification code.");
        }
    }
}