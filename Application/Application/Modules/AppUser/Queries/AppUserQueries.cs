using DTOs.AppUser;
using Entities.Models.AppUser;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.AppUser.Queries;

public class AppUserQueries
{
    public sealed record GetAllAppUsersQuery() : IRequest<List<AppUserModel>>;
    public sealed record GetNonAdminUsersByRoleQuery(int RoleId) : IRequest<IEnumerable<AppUserDTO>>;
    public sealed record GetNonAdminUsersExcludingRoleQuery(int RoleId) : IRequest<IEnumerable<AppUserDTO>>;
    public sealed record GetAppUserByIdQuery(int Id) : IRequest<AppUserDTO?>;
    public sealed record GetFilteredUsersQuery(Request Request) : IRequest<Response>;
    public sealed record CheckEmailExistsQuery(string Email, int UserId = 0) : IRequest<bool>;
}