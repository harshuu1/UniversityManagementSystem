using Application.Modules.Auth.Handler;
using DTOs.Auth;
using Entities.Models.AppUser;
using MediatR;

namespace Application.Modules.Auth.Commands;

public class AuthCommands
{
    // Auth / Session
    public sealed record LoginUserCommand(LoginRequest Request) : IRequest<AuthDTO>;
    public sealed record ChangePasswordCommand(ChangePasswordRequest Request, int CurrentUserId, bool IsAdminChange) : IRequest<string>;
    public sealed record CreateSessionCommand(CreateSessionParam Request) : IRequest<UserSessionModel>;
    public sealed record UpdateTokenCommand(Guid SessionId, string NewJwtToken) : IRequest<bool>;
    public sealed record InvalidateSessionCommand(Guid SessionId) : IRequest<bool>;
    public sealed record UpdateLastAccessedCommand(Guid SessionId) : IRequest;
}