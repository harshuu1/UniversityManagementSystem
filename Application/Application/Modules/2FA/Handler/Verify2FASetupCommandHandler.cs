using Application.Modules.Auth.Queries;
using Dapper;
using DTOs.Auth2faDTO;
using Interfaces;
using MediatR;
using Services;
using static Application.Modules.Auth.Commands.Auth2FACommands;
using static DapperDB.DapperDbContext;

namespace Application.Modules.Auth.Handler;

public class Verify2FASetupCommandHandler(
    DbContext context,
    ITwoFactorProvider twoFactorProvider,
    SetupSmsOtpCache smsCache,
    TotpAttemptTracker attemptTracker)
    : IRequestHandler<Verify2FASetupCommand, Verify2FASetupResult>
{
    public async Task<Verify2FASetupResult> Handle(Verify2FASetupCommand command, CancellationToken ct)
    {
        var req = command.Request;
        using var con = context.CreateConnection();

        var user = await con.QueryFirstOrDefaultAsync<dynamic>(
            AuthSqlQueries.GetUserById,
            new { req.UserId })
            ?? throw new Exception("User not found");

        // 1. Check setup lockout
        if (await attemptTracker.IsSetupLockedOutAsync(req.UserId))
        {
            var secs = await attemptTracker.GetSetupLockoutSecondsRemainingAsync(req.UserId);
            return Verify2FASetupResult.Locked(secs);
        }

        bool smsValid = false;
        bool totpValid = false;

        // 2. SMS OTP verify (cached after first successful pass so window re-use is prevented)
        if (!string.IsNullOrEmpty(req.SmsOtp) &&
            !string.IsNullOrEmpty((string?)user.PhoneNo))
        {
            if (smsCache.IsSmsVerified(req.UserId))
            {
                smsValid = true;
            }
            else
            {
                smsValid = await twoFactorProvider.VerifySmsOtpAsync(
                    (string)user.PhoneNo, req.SmsOtp);

                if (smsValid)
                    smsCache.MarkSmsVerified(req.UserId);
            }
        }

        // 3. TOTP verify (only needed for mode = "both")
        if (!string.IsNullOrEmpty(req.TotpToken) &&
            !string.IsNullOrEmpty((string?)user.TotpSecretEncrypted))
        {
            totpValid = await twoFactorProvider.VerifyTotpForSetupAsync(
                (string)user.TotpSecretEncrypted, req.TotpToken);
        }

        // 4. Mode check
        bool passed = req.Mode switch
        {
            "both" => smsValid && totpValid,
            "otp" => smsValid,
            _ => false
        };

        if (!passed)
        {
            await attemptTracker.RecordSetupFailureAsync(req.UserId);

            // Re-check: did that failure push us over the lockout threshold?
            if (await attemptTracker.IsSetupLockedOutAsync(req.UserId))
            {
                smsCache.Clear(req.UserId);
                var secs = await attemptTracker.GetSetupLockoutSecondsRemainingAsync(req.UserId);
                return Verify2FASetupResult.Locked(secs);
            }

            int failCount = await attemptTracker.GetSetupFailedAttemptCountAsync(req.UserId);
            int remaining = Math.Max(0, TotpAttemptTracker.MaxSetupFailedAttempts - failCount);
            return Verify2FASetupResult.Failed(remaining);
        }

        // 5. Success — activate 2FA
        smsCache.Clear(req.UserId);
        await attemptTracker.ResetSetupAttemptsAsync(req.UserId);
        await con.ExecuteAsync(Auth2FASqlQueries.ConfirmTwoFactor, new { req.UserId });

        return Verify2FASetupResult.Ok();
    }
}