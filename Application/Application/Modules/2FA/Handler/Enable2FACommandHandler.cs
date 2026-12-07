using Application.Modules.Auth.Queries;
using Dapper;
using Entities.Enums;
using Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;
using Services;
using static Application.Modules.Auth.Commands.Auth2FACommands;
using static DapperDB.DapperDbContext;

namespace Application.Modules.Auth.Handler;

public class Enable2FACommandHandler(
    DbContext context,
    ITwoFactorProvider twoFactorProvider,
    TotpAttemptTracker attemptTracker,
    SetupResendCooldownCache cooldown,
    SmsProviderBackoffCache smsBackoff,
    ILogger<Enable2FACommandHandler> logger,
    DbOtpDeliveryService? dbOtpService = null)
    : IRequestHandler<Enable2FACommand, Enable2FAResult>
{
    public async Task<Enable2FAResult> Handle(Enable2FACommand command, CancellationToken ct)
    {
        var req = command.Request;
        var isOtpOnly = string.Equals(req.Mode, "otp", StringComparison.OrdinalIgnoreCase);

        var isLocked = await attemptTracker.IsSetupLockedOutAsync(req.UserId);
        if (isLocked)
        {
            var lockedSeconds = await attemptTracker.GetSetupLockoutSecondsRemainingAsync(req.UserId);
            throw new TotpLockoutException(lockedSeconds);
        }

        if (string.IsNullOrWhiteSpace(req.Email))
            throw new InvalidOperationException("Email is required for 2FA setup.");

        if (string.IsNullOrWhiteSpace(req.Phone) || !req.Phone.StartsWith("+"))
            throw new InvalidOperationException("A valid phone number with country code is required.");

        var cooldownWait = cooldown.GetCooldownRemaining(req.UserId);
        if (cooldownWait > 0)
            throw new InvalidOperationException($"Please wait {cooldownWait} seconds before requesting a new code.");

        if (smsBackoff.IsBackedOff(req.Phone))
        {
            var secs = smsBackoff.GetSecondsRemaining(req.Phone);
            var mins = (int)Math.Ceiling(secs / 60.0);
            cooldown.SetCooldown(req.UserId);
            throw new InvalidOperationException($"SMS temporarily unavailable. Please try again in {mins} minute{(mins == 1 ? "" : "s")}.");
        }

        using var con = context.CreateConnection();

        string? plainSecret = null;
        string? qrCodeUrl = null;

        if (isOtpOnly)
        {
            await con.ExecuteAsync(
                Auth2FASqlQueries.UpdateTwoFactorContactOnly,
                new
                {
                    TwoFactorEmail = req.Email.Trim(),
                    TwoFactorPhone = req.Phone.Trim(),
                    req.UserId
                });
        }
        else
        {
            var existingSecret = await con.QueryFirstOrDefaultAsync<string>(
                Auth2FASqlQueries.GetTotpSecret,
                new { req.UserId });

            var encryptedSecret = !string.IsNullOrEmpty(existingSecret)
                ? existingSecret
                : await twoFactorProvider.RegisterUserAsync(req.Email.Trim(), req.Phone.Trim(), "91");

            await con.ExecuteAsync(
                Auth2FASqlQueries.UpdateTwoFactorSetup,
                new
                {
                    TotpSecretEncrypted = encryptedSecret,
                    TwoFactorEmail = req.Email.Trim(),
                    TwoFactorPhone = req.Phone.Trim(),
                    req.UserId
                });

            plainSecret = twoFactorProvider.DecryptAndNormalise(encryptedSecret)
                .Trim().ToUpperInvariant().Replace(" ", "").Replace("-", "");

            qrCodeUrl = twoFactorProvider.GenerateQrCodeUrl(req.Email.Trim(), plainSecret);
        }

        try
        {
            dbOtpService?.RegisterUserId(req.UserId, req.Phone.Trim());

            var userName = await con.QueryFirstOrDefaultAsync<string>(
                $"SELECT FirstName + ' ' + LastName FROM [{DatabaseSchema.Admin}].AppUser WHERE Id = @UserId",
                new { req.UserId });

            dbOtpService?.RegisterUserName(req.UserId, userName ?? req.Email.Trim());

            await twoFactorProvider.SendOtpAsync(req.Phone.Trim(), "sms");

            cooldown.SetCooldown(req.UserId);
        }
        catch (OtpDeliveryException ex)
        {
            cooldown.SetCooldown(req.UserId);

            if (ex is TwilioDeliveryException { ProviderErrorCode: 60203 } ||
                ex is MicrosoftDeliveryException { ProviderErrorCode: 429 })
            {
                smsBackoff.SetBackoff(req.Phone.Trim(), minutes: 5);

                var dbLockSecs = await attemptTracker.GetSetupLockoutSecondsRemainingAsync(req.UserId);
                if (dbLockSecs > 0) throw new TotpLockoutException(dbLockSecs);
            }

            logger.LogError("[2FA] Provider error Code={Code} Phone={Phone} Msg={Msg}",
                ex.ProviderErrorCode, req.Phone, ex.Message);

            throw new InvalidOperationException(ex.Message, ex);
        }
        catch (Exception ex) when (ex is not TotpLockoutException && ex is not InvalidOperationException)
        {
            logger.LogError(ex, "[2FA] Unexpected error for user {UserId}. Type={ExType} Inner={InnerMsg}",
                req.UserId, ex.GetType().FullName, ex.InnerException?.Message ?? "none");

            cooldown.SetCooldown(req.UserId);
            throw new InvalidOperationException("Failed to send verification code. Please try again.");
        }

        return new Enable2FAResult(plainSecret, qrCodeUrl);
    }
}