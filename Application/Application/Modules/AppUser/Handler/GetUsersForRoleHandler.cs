using DTOs.AppUser;
using Entities.Models.AppUser;
using Interfaces;
using MediatR;
using static Application.Modules.AppUser.Queries.AppUserQueries;

namespace Application.Modules.AppUser.Handler;

public class GetUsersForRoleHandler(IAppUser repository) : IRequestHandler<GetNonAdminUsersExcludingRoleQuery, IEnumerable<AppUserDTO>>
{
    public async Task<IEnumerable<AppUserDTO>> Handle(GetNonAdminUsersExcludingRoleQuery request, CancellationToken cancellationToken) => await repository.GetUsersForRole(request.RoleId);
}