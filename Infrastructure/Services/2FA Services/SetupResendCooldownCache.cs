using Microsoft.Extensions.Caching.Memory;

namespace Services;

public class SetupResendCooldownCache(IMemoryCache cache)
{
    private const string Prefix = "setup_resend_cd:";
    private const int CooldownSeconds = 30;

    // Seconds remaining before this user may request another OTP.

    public int GetCooldownRemaining(int userId)
    {
        if (!cache.TryGetValue<DateTime>(Prefix + userId, out var until))
            return 0;
        var remaining = (int)(until - DateTime.UtcNow).TotalSeconds;
        return remaining > 0 ? remaining : 0;
    }


    // Starts (or resets) the 30-second cooldown window for this user.
    public void SetCooldown(int userId)
        => cache.Set(Prefix + userId, DateTime.UtcNow.AddSeconds(CooldownSeconds),
                     TimeSpan.FromSeconds(CooldownSeconds));
}
