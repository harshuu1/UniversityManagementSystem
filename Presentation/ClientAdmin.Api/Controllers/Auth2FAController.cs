using DTOs.Auth2faDTO;
using Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Services;
using static Application.Modules.Auth.Commands.Auth2FACommands;
using static Application.Modules.Auth.Queries.Auth2FAQueries;

namespace ClientAdmin.Api.Controllers;

[Route("auth")]
[ApiController]
public class Auth2FAController(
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

    private static string MaskPhone(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone)) return "";
        var digits = new string([.. phone.Where(char.IsDigit)]);
        if (digits.Length < 4) return phone;

        int ccDigitCount;
        if (digits.StartsWith("1")) ccDigitCount = 1; // USA, Canada (+1)
        else if (digits.Length >= 2 &&
                 "20,27,30,31,32,33,34,36,39,40,41,43,44,45,46,47,48,49,51,52,53,54,55,56,57,58,60,61,62,63,64,65,66,81,82,84,86,90,91,92,93,94,95,98"
                 .Split(',').Any(cc => digits.StartsWith(cc))) ccDigitCount = 2;
        else ccDigitCount = 3; 

        ccDigitCount = Math.Min(ccDigitCount, digits.Length - 3);

        string countryCode = "+" + digits.Substring(0, ccDigitCount);
        string local = digits.Substring(ccDigitCount);

        if (local.Length <= 2) return "+" + digits; 

        string masked = new string('*', local.Length - 2);
        string last2 = local.Substring(local.Length - 2);

        return $"{countryCode}{masked}{last2}";
    }

    // Verify OTP (Login 2FA)

    [HttpPost("verify-otp")]
    public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequest req)
    {
        try
        {
            var auth = await _sender.Send(new VerifyLoginOtpCommand(req));

            var result = await _sessionService.CreateAsync(
                auth,
                req.RememberMe,
                HttpContext.Connection.RemoteIpAddress?.ToString(),
                Request.Headers.UserAgent.ToString());

            SetCookies(result.SessionId, req.RememberMe, result.Expiry);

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
        catch (TotpLockoutException lockEx)
        {
            return StatusCode(429, new
            {
                success = false,
                message = lockEx.Message,
                lockedSeconds = lockEx.LockedSeconds
            });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { success = false, message = ex.Message });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[2FA] verify-otp error: {ex.Message}");
            return BadRequest(new { success = false, message = "Verification failed. Please try again." });
        }
    }

    // Enable 2FA

    [HttpPost("enable-2fa")]
    public async Task<IActionResult> Enable2FA([FromBody] Enable2FARequest req)
    {
        try
        {
            var result = await _sender.Send(new Enable2FACommand(req));
            var isOtpOnly = string.Equals(req.Mode, "otp", StringComparison.OrdinalIgnoreCase);

            return Ok(new
            {
                success = true,
                message = isOtpOnly
                    ? "OTP sent to your registered phone number."
                    : "2FA setup initiated. Scan QR code with your authenticator app.",
                qrCodeUrl = isOtpOnly ? null : result.QrCodeUrl,
                secret = isOtpOnly ? null : result.Secret
            });
        }
        catch (TotpLockoutException ex)
        {
            return StatusCode(429, new
            {
                success = false,
                message = "Account temporarily locked due to too many attempts.",
                isLocked = true,
                lockedSeconds = ex.LockedSeconds
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[2FA] enable-2fa unexpected error: {ex.Message}");
            return StatusCode(500, new { success = false, message = "An unexpected error occurred." });
        }
    }

    // Verify 2FA Setup

    [HttpPost("verify-2fa")]
    public async Task<IActionResult> Verify2FASetup([FromBody] Verify2FARequest req)
    {
        var result = await _sender.Send(new Verify2FASetupCommand(req));

        if (result.IsLocked)
        {
            return StatusCode(429, new
            {
                success = false,
                isLocked = true,
                lockedSeconds = result.LockedSeconds,
                message = result.Message
            });
        }

        if (!result.Success)
        {
            return StatusCode(401, new
            {
                success = false,
                attemptsRemaining = result.AttemptsRemaining,
                message = $"Invalid verification codes. {result.AttemptsRemaining} attempts remaining."
            });
        }

        return Ok(new { success = true, message = "2FA enabled successfully!" });
    }

    // Disable 2FA

    [HttpPost("disable-2fa")]
    public async Task<IActionResult> Disable2FA([FromBody] Disable2FARequest req)
    {
        if (req == null || req.UserId <= 0)
            return BadRequest(new { message = "Invalid user ID." });

        try
        {
            await _sender.Send(new Disable2FACommand(req.UserId));
            return Ok(new { message = "2FA disabled successfully." });
        }
        catch (ApplicationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    // 2FA Status

    [HttpGet("2fa-status")]
    public async Task<IActionResult> Get2FAStatus([FromQuery] int userId)
    {
        var status = await _sender.Send(new Get2FAStatusQuery(userId));
        return Ok(status);
    }

    [HttpGet("2fa-mode")]
    public async Task<IActionResult> Get2FAMode([FromQuery] int userId)
    {
        if (userId <= 0)
            return BadRequest(new { message = "Invalid user ID." });

        var status = await _sender.Send(new Get2FAStatusQuery(userId)) as TwoFactorStatusDTO;

        if (status is null)
            return NotFound(new { message = "User not found." });

        // HasTotpConfigured = true  → user set up OTP + Authenticator ("both")
        // HasTotpConfigured = false → user set up SMS-only ("otp")
        var mode = status.HasTotpConfigured ? "both" : "otp";

        return Ok(new
        {
            mode,
            maskedPhone = MaskPhone(status.TwoFactorPhone)
        });
    }

    [HttpGet("resend-cooldown")]
    public async Task<IActionResult> GetResendCooldown([FromQuery] int userId)
    {
        if (userId <= 0) return BadRequest();
        var remaining = await _sender.Send(new GetResendCooldownQuery(userId));
        return Ok(new { remainingSeconds = remaining });
    }
    // Resend OTP (login flow)

    [HttpPost("resend-otp")]
    public async Task<IActionResult> ResendOtp([FromBody] SendOtpRequest req)
    {
        if (req.UserId <= 0)
            return BadRequest(new { message = "Invalid user ID." });

        await _sender.Send(new ResendOtpCommand(req.UserId, req.Method ?? "sms"));

        return Ok(new
        {
            success = true,
            message = $"OTP sent via {req.Method}",
            retryAfterSeconds = 45
        });
    }

    // Resend OTP (setup flow)

    [HttpPost("resend-setup-otp")]
    public async Task<IActionResult> ResendSetupOtp([FromBody] ResendSetupOtpRequest req)
    {
        try
        {
            await _sender.Send(new ResendOtpCommand(req.UserId, req.Channel ?? "sms"));
            return Ok(new { success = true, message = "OTP resent successfully." });
        }
        catch (TotpLockoutException ex)
        {
            return StatusCode(429, new
            {
                success = false,
                isLocked = true,
                lockedSeconds = ex.LockedSeconds,
                message = ex.Message
            });
        }
        catch (ApplicationException ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[2FA] resend-setup-otp unexpected error: {ex.Message}");
            return StatusCode(500, new { success = false, message = "Failed to resend code. Please try again." });
        }
    }

    // Check Setup Lockout

    [HttpGet("check-setup-lockout")]
    public async Task<IActionResult> CheckSetupLockout([FromQuery] int userId)
    {
        if (userId <= 0)
            return BadRequest(new { message = "Invalid user ID." });

        var result = await _sender.Send(new CheckSetupLockoutQuery(userId));

        return Ok(new
        {
            isLocked = result.IsLockedOut,
            lockedSeconds = result.LockedSeconds
        });
    }

    // Check Login Lockout

    [HttpPost("check-lockout")]
    public async Task<IActionResult> CheckLockout([FromBody] CheckLockoutRequest req)
    {
        if (req.UserId <= 0)
            return BadRequest(new { message = "Invalid user ID." });

        var isLocked = await _sender.Send(new CheckLockoutQuery(req.UserId));

        if (!isLocked.IsLockedOut)
            return Ok(new { isLockedOut = false, lockedSeconds = 0 });

        return Ok(new { isLockedOut = true, lockedSeconds = isLocked.LockedSeconds });
    }
}