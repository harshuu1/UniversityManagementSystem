using DTOs.AppUser;
using Interfaces;
using MediatR;
using static Application.Modules.AppUser.Queries.AppUserQueries;

namespace Application.Modules.AppUser.Handler;

public class GetAppUserByRoleIdHandler(IAppUser repository) : IRequestHandler<GetNonAdminUsersByRoleQuery, IEnumerable<AppUserDTO>>
{
    public async Task<IEnumerable<AppUserDTO>> Handle(GetNonAdminUsersByRoleQuery request, CancellationToken cancellationToken)
    {
        return await repository.GetAppUserByRoleId(request.RoleId);
    }
}