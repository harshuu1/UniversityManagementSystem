using Entities.Models.AppUser;
using MediatR;

namespace Application.Modules.Auth.Queries;

public class AuthQueries
{
    // Session Queries
    public sealed record ValidateSessionQuery(Guid SessionId) : IRequest<bool>;
    public sealed record GetSessionByIdQuery(Guid SessionId) : IRequest<UserSessionModel>;

    // User Queries
    public sealed record GetUserByIdForRenewTokenQuery(int UserId) : IRequest<AppUserModel>;
    public sealed record IsPasswordExpiredQuery(int UserId) : IRequest<bool>;
    public sealed record GenerateJwtTokenQuery(AppUserModel User, bool IsPasswordExpired) : IRequest<string>;
}