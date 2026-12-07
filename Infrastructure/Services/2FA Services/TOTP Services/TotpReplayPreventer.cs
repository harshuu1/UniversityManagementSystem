using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace Services;

//Prevent the same OTP(TOTP code) from being used more than once within its valid time window.
public class TotpReplayPreventer(IMemoryCache cache, ILogger<TotpReplayPreventer> logger)
{
    private readonly IMemoryCache _cache = cache;
    private readonly ILogger<TotpReplayPreventer> _logger = logger;
    private const string KeyPrefix = "totp_used:";

    /// <summary>Returns true if this token was already used (replay detected).</summary>
    public bool IsAlreadyUsed(int userId, string token)
    {
        if (_cache.TryGetValue(BuildKey(userId, token), out _))
        {
            _logger.LogWarning(
                "[2FA] Replay attack detected — token {Token} already used by user {UserId}",
                token, userId);
            return true;
        }
        return false;
    }

    public void MarkAsUsed(int userId, string token)
    {
        _cache.Set(BuildKey(userId, token), true, TimeSpan.FromSeconds(90));
        _logger.LogDebug("[2FA] Token {Token} marked as used for user {UserId}", token, userId);
    }

    private static string BuildKey(int userId, string token)
        => $"{KeyPrefix}{userId}:{token}";
}