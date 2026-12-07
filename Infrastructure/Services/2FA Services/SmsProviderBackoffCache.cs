using Microsoft.Extensions.Caching.Memory;

namespace Services;

public class SmsProviderBackoffCache(IMemoryCache cache)
{
    private static string Key(string phone) => $"sms_backoff:{phone.Trim()}";

    public bool IsBackedOff(string phone) =>
        cache.TryGetValue(Key(phone), out _);

    public int GetSecondsRemaining(string phone)
    {
        if (cache.TryGetValue(Key(phone), out DateTimeOffset expiry))
            return Math.Max(0, (int)(expiry - DateTimeOffset.UtcNow).TotalSeconds);
        return 0;
    }

    public void SetBackoff(string phone, int minutes = 5)
    {
        var expiry = DateTimeOffset.UtcNow.AddMinutes(minutes);
        cache.Set(Key(phone), expiry, expiry);
    }
}