using DTOs.Auth2faDTO;
using MediatR;

namespace Application.Modules.Auth.Queries;

public class Auth2FAQueries
{
    // 2FA Queries
    public sealed record Get2FAStatusQuery(int UserId) : IRequest<TwoFactorStatusDTO>;
    public sealed record CheckLockoutQuery(int UserId) : IRequest<CheckLockoutResult>;
    public sealed record CheckSetupLockoutQuery(int UserId) : IRequest<CheckLockoutResult>;
    public sealed record GetResendCooldownQuery(int UserId) : IRequest<int>;
    // Result DTOs
    public sealed record CheckLockoutResult(bool IsLockedOut, int LockedSeconds);
}
