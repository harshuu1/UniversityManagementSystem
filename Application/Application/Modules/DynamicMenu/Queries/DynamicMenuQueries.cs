using DTOs.DynamicMenu;
using MediatR;

namespace Application.Modules.DynamicMenu.Queries
{
    public class DynamicMenuQueries
    {
        // Get All Menus By RoleId
        public sealed record GetMenuQuery() : IRequest<List<MenuDTO>>;
        // Get All Form Permissions
        public sealed record GetFormPermissionsQuery() : IRequest<IEnumerable<RoleFormPermissionDTO>>;
        // Get All Redirect Permissions
        public sealed record GetRedirectPermissionsQuery() : IRequest<IEnumerable<RedirectPermissionDTO>>;
    }
}