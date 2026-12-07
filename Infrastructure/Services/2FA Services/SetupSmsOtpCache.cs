using Microsoft.Extensions.Caching.Memory;

namespace Services;

public class SetupSmsOtpCache(IMemoryCache cache)
{
    private const string Prefix = "setup_sms_verified:";
    private const string TimestampPfx = "setup_sms_ts:";

    public void MarkSmsVerified(int userId)
    {
        cache.Set(Prefix + userId, true, TimeSpan.FromMinutes(5));
        cache.Set(TimestampPfx + userId, DateTime.UtcNow, TimeSpan.FromMinutes(5));
    }

    public bool IsSmsVerified(int userId)
        => cache.TryGetValue(Prefix + userId, out _);

    public void Clear(int userId)
    {
        cache.Remove(Prefix + userId);
        cache.Remove(TimestampPfx + userId);
    }

    public void ClearOnLockout(int userId) => Clear(userId);
}