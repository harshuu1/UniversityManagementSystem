using DTOs.DynamicMenu;
using Interfaces;
using MediatR;
using static Application.Modules.DynamicMenu.Queries.DynamicMenuQueries;

namespace Application.Modules.DynamicMenu.Handler
{
    public class GetRedirectPermissionHandler(IDynamicMenu context) : IRequestHandler<GetRedirectPermissionsQuery, IEnumerable<RedirectPermissionDTO>>
    {
        public async Task<IEnumerable<RedirectPermissionDTO>> Handle(GetRedirectPermissionsQuery request, CancellationToken cancellationToken)
        {
            return await context.GetRedirectPermissionByRoleId();
        }
    }
}