using DTOs.Auth;
using Entities.Models.AppUser;
using Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using static Application.Modules.Auth.Commands.AuthCommands;
using static Application.Modules.Auth.Queries.AuthQueries;

namespace ClientAdmin.Api.Controllers;

[Route("auth")]
[ApiController]
public class AuthController(
    ISender sender,
    ISessionService sessionService,
    IConfiguration configuration) : ControllerBase
{
    private readonly ISender _sender = sender;
    private readonly ISessionService _sessionService = sessionService;
    private readonly IConfiguration _configuration = configuration;

    private string Port =>
        new Uri(_configuration["BackendUiUrl"] ?? "http://localhost").Port.ToString();

    private void SetCookies(Guid sid, bool remember, DateTime expiry)
    {
        var opt = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Expires = expiry
        };
        Response.Cookies.Append($"SessionId_{Port}", sid.ToString(), opt);
        Response.Cookies.Append($"RememberMe_{Port}", remember.ToString(), opt);
    }

    private void ClearCookies()
    {
        Response.Cookies.Delete($"SessionId_{Port}");
        Response.Cookies.Delete($"RememberMe_{Port}");
        Response.Cookies.Delete($"LastAccessedUrl_{Port}");
    }

    // Validate Session

    [HttpGet("validate-session")]
    public async Task<IActionResult> ValidateSession()
    {
        if (!Request.Cookies.TryGetValue($"SessionId_{Port}", out var sid) ||
            !Guid.TryParse(sid, out var sessionId))
            return Unauthorized();

        var ok = await _sender.Send(new ValidateSessionQuery(sessionId));
        if (!ok) { ClearCookies(); return Unauthorized(); }

        return Ok(new { message = "Session valid" });
    }

    // Session Info

    [HttpGet("session-info")]
    public async Task<IActionResult> GetSessionInfo()
    {
        if (!Request.Cookies.TryGetValue($"SessionId_{Port}", out var sid) ||
            !Guid.TryParse(sid, out var sessionId))
            return Unauthorized();

        var session = await _sender.Send(new GetSessionByIdQuery(sessionId));
        if (session == null || !session.IsActive) return Unauthorized();

        if (session.ExpiryDate < DateTime.UtcNow)
        {
            await _sender.Send(new InvalidateSessionCommand(sessionId));
            ClearCookies();
            return Unauthorized();
        }

        var remaining = session.ExpiryDate - DateTime.UtcNow;
        return Ok(new
        {
            sessionId = session.SessionId,
            expiryDate = session.ExpiryDate,
            secondsRemaining = (int)remaining.TotalSeconds,
            minutesRemaining = (int)remaining.TotalMinutes,
            rememberMe = session.RememberMe,
            isActive = session.IsActive
        });
    }

    // Login

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var auth = await _sender.Send(new LoginUserCommand(request));

        if (auth.IsTwoFactorRequired)
        {
            return Ok(new
            {
                twoFactorRequired = true,
                userId = auth.ID,
                email = auth.Email,
                phone = auth.PhoneNo
            });
        }

        return await CreateSessionAndRespond(auth, request.RememberMe);
    }

    // Renew JWT

    [HttpPost("renew-jwttoken")]
    public async Task<IActionResult> RenewToken()
    {
        if (!Request.Cookies.TryGetValue($"SessionId_{Port}", out var sid) ||
            !Guid.TryParse(sid, out var sessionId))
            return Unauthorized();

        var session = await _sender.Send(new GetSessionByIdQuery(sessionId));
        if (session == null || !session.IsActive) return Unauthorized();

        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(session.JwtToken);
        var userId = int.Parse(jwt.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);

        var user = await _sender.Send(new GetUserByIdForRenewTokenQuery(userId));
        var expired = await _sender.Send(new IsPasswordExpiredQuery(userId));
        var token = await _sender.Send(new GenerateJwtTokenQuery(user, expired));

        await _sender.Send(new UpdateTokenCommand(sessionId, token));
        return Ok(new { token, message = "Token refreshed" });
    }

    // Logout

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        if (Request.Cookies.TryGetValue($"SessionId_{Port}", out var sid) &&
            Guid.TryParse(sid, out var sessionId))
        {
            await _sender.Send(new InvalidateSessionCommand(sessionId));
        }

        ClearCookies();
        return Ok();
    }

    // Change Password

    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest req)
    {
        var uid = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return Ok(await _sender.Send(
            new ChangePasswordCommand(req, req.UserId > 0 ? req.UserId : uid, req.UserId > 0)));
    }

    // Private: session creation

    private async Task<IActionResult> CreateSessionAndRespond(AuthDTO auth, bool rememberMe)
    {
        var result = await _sessionService.CreateAsync(
            auth,
            rememberMe,
            HttpContext.Connection.RemoteIpAddress?.ToString(),
            Request.Headers.UserAgent.ToString());

        SetCookies(result.SessionId, rememberMe, result.Expiry);

        return Ok(new
        {
            auth.ID,
            auth.FirstName,
            auth.LastName,
            auth.Email,
            auth.PhoneNo,
            auth.RoleId,
            auth.IsPasswordExpired,
            auth.IsFirstPasswordChange,
            token = result.JwtToken,
            twoFactorRequired = false
        });
    }
}