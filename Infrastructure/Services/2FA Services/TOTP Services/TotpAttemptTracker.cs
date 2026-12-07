using Interfaces;
using Microsoft.Extensions.Logging;

namespace Services;

public class TotpAttemptTracker(
    IAuth2FA auth,
    ILogger<TotpAttemptTracker> logger)
{
    // Login constants
    public const int MaxFailedAttempts = 5;
    public const int LockoutMinutes = 1;   // set to 1 for dev/testing

    // Setup constants
    public const int MaxSetupFailedAttempts = 5;
    public const int SetupLockoutMinutes = 1;   // set to 1 for dev/testing

    //  LOGIN

    public async Task<bool> IsLockedOutAsync(int userId)
    {
        var (_, lockedUntil) = await auth.GetOtpLockoutAsync(userId);
        if (lockedUntil == null) return false;
        if (DateTime.UtcNow < lockedUntil.Value) return true;

        await auth.ResetOtpLockoutAsync(userId);
        logger.LogInformation("[2FA] Login lockout expired for user {UserId} — reset", userId);
        return false;
    }

    public async Task<int> GetLockoutSecondsRemainingAsync(int userId)
    {
        var (_, lockedUntil) = await auth.GetOtpLockoutAsync(userId);
        if (lockedUntil == null) return 0;
        var remaining = (int)(lockedUntil.Value - DateTime.UtcNow).TotalSeconds;
        return remaining > 0 ? remaining : 0;
    }

    public async Task RecordFailureAsync(int userId)
    {
        var (count, lockedUntil) = await auth.GetOtpLockoutAsync(userId);

        if (lockedUntil.HasValue && DateTime.UtcNow < lockedUntil.Value)
        {
            logger.LogWarning("[2FA] User {UserId} is already login-locked — skipping increment", userId);
            return;
        }

        count++;
        DateTime? newLockedUntil = count >= MaxFailedAttempts
            ? DateTime.UtcNow.AddMinutes(LockoutMinutes)
            : null;

        await auth.SetOtpLockoutAsync(userId, count, newLockedUntil);

        if (newLockedUntil.HasValue)
            logger.LogWarning("[2FA] User {UserId} login-locked until {Until}", userId, newLockedUntil);
        else
            logger.LogWarning("[2FA] Login failed attempt {Count}/{Max} for user {UserId}",
                count, MaxFailedAttempts, userId);
    }

    public async Task RecordSuccessAsync(int userId)
    {
        await auth.ResetOtpLockoutAsync(userId);
        logger.LogInformation("[2FA] User {UserId} — login attempt counter reset", userId);
    }

    public async Task<int> GetFailedAttemptCountAsync(int userId)
    {
        var (count, _) = await auth.GetOtpLockoutAsync(userId);
        return count;
    }

    //  SETUP

    public async Task<bool> IsSetupLockedOutAsync(int userId)
    {
        var (_, lockedUntil) = await auth.GetSetupLockoutAsync(userId);
        if (lockedUntil == null) return false;
        if (DateTime.UtcNow < lockedUntil.Value) return true;

        await auth.ResetSetupLockoutAsync(userId);
        logger.LogInformation("[2FA Setup] Lockout expired for user {UserId} — reset", userId);
        return false;
    }

    public async Task<int> GetSetupLockoutSecondsRemainingAsync(int userId)
    {
        var (_, lockedUntil) = await auth.GetSetupLockoutAsync(userId);
        if (lockedUntil == null) return 0;
        var remaining = (int)(lockedUntil.Value - DateTime.UtcNow).TotalSeconds;
        return remaining > 0 ? remaining : 0;
    }

    public async Task RecordSetupFailureAsync(int userId)
    {
        var (count, lockedUntil) = await auth.GetSetupLockoutAsync(userId);

        if (lockedUntil.HasValue && DateTime.UtcNow < lockedUntil.Value)
        {
            logger.LogWarning("[2FA Setup] User {UserId} is already setup-locked — skipping increment", userId);
            return;
        }

        count++;
        DateTime? newLockedUntil = count >= MaxSetupFailedAttempts
            ? DateTime.UtcNow.AddMinutes(SetupLockoutMinutes)
            : null;

        await auth.SetSetupLockoutAsync(userId, count, newLockedUntil);

        if (newLockedUntil.HasValue)
            logger.LogWarning("[2FA Setup] User {UserId} setup-locked for {Min} min until {Until}",
                userId, SetupLockoutMinutes, newLockedUntil);
        else
            logger.LogWarning("[2FA Setup] Failed setup attempt {Count}/{Max} for user {UserId}",
                count, MaxSetupFailedAttempts, userId);
    }

    public async Task ResetSetupAttemptsAsync(int userId)
    {
        await auth.ResetSetupLockoutAsync(userId);
        logger.LogInformation("[2FA Setup] User {UserId} — setup attempt counter reset", userId);
    }

    public async Task<int> GetSetupFailedAttemptCountAsync(int userId)
    {
        var (count, _) = await auth.GetSetupLockoutAsync(userId);
        return count;
    }
}

public class TotpLockoutException(int lockedSeconds)
    : Exception($"Account temporarily locked. Try again in {lockedSeconds} seconds.")
{
    public int LockedSeconds { get; } = lockedSeconds;
}