using DTOs.DynamicMenu;
using Interfaces;
using MediatR;
using static Application.Modules.DynamicMenu.Queries.DynamicMenuQueries;

namespace Application.Modules.DynamicMenu.Handler
{
    public class GetFormPermissionsHandler(IDynamicMenu context) : IRequestHandler<GetFormPermissionsQuery, IEnumerable<RoleFormPermissionDTO>>
    {
        public async Task<IEnumerable<RoleFormPermissionDTO>> Handle(GetFormPermissionsQuery request, CancellationToken cancellationToken)
        {
            return await context.GetFormPermissionByRoleId();
        }
    }
}