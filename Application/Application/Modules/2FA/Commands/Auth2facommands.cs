using DTOs.Auth;
using DTOs.Auth2faDTO;
using MediatR;

namespace Application.Modules.Auth.Commands;

public class Auth2FACommands
{
    // 2FA: Login verification
    public sealed record VerifyLoginOtpCommand(VerifyOtpRequest Request) : IRequest<AuthDTO>;

    // 2FA: Setup
    public sealed record Enable2FACommand(Enable2FARequest Request) : IRequest<Enable2FAResult>;
    public sealed record Verify2FASetupCommand(Verify2FARequest Request) : IRequest<Verify2FASetupResult>;

    // 2FA: Disable
    public sealed record Disable2FACommand(int UserId) : IRequest;

    // 2FA: Resend OTP
    public sealed record ResendOtpCommand(int UserId, string Channel = "sms") : IRequest;

    // Result DTOs
    public sealed record Enable2FAResult(string? Secret, string? QrCodeUrl); // ← nullables
}