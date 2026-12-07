using DTOs.Auth;
using Entities.Models.AppUser;
using Interfaces;
using Microsoft.Extensions.Options;

namespace Services;

public class SessionService(
    IAuth auth,
    IOptions<SessionSettings> sessionSettings) : ISessionService
{
    private readonly IAuth _auth = auth;
    private readonly SessionSettings _sessionSettings = sessionSettings.Value;

    private DateTime SessionExpiry(bool rememberMe) =>
        rememberMe
            ? DateTime.UtcNow.AddDays(_sessionSettings.LongSessionDays)
            : DateTime.UtcNow.AddMinutes(_sessionSettings.ShortSessionMinutes);

    public async Task<SessionResult> CreateAsync(
        AuthDTO auth,
        bool rememberMe,
        string? ipAddress,
        string? userAgent)
    {
        var expiry = SessionExpiry(rememberMe);

        var session = await _auth.CreateSessionAsync(new CreateSessionParam
        {
            UserId = auth.ID,
            JwtToken = auth.Token,
            RememberMe = rememberMe,
            ExpiryDate = expiry,
            IpAddress = ipAddress,
            UserAgent = userAgent
        });

        return new SessionResult(session.SessionId, session.JwtToken, expiry);
    }
}