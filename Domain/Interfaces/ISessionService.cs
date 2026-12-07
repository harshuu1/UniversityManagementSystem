using DTOs.Auth;

namespace Interfaces;

public interface ISessionService
{
    Task<SessionResult> CreateAsync(
        AuthDTO auth,
        bool rememberMe,
        string? ipAddress,
        string? userAgent);
}

public record SessionResult(Guid SessionId, string? JwtToken, DateTime Expiry);