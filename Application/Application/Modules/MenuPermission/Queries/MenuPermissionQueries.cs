using DTOs.MenuPermission;
using Entities.Models.Menu;
using Entities.Models.MenuPermission;
using MediatR;

namespace Application.Modules.MenuPermission.Queries
{
    public class MenuPermissionQueries
    {
        // GetAll Data MenuPermission.
        public sealed record GetAllMenuPermissionQuery() : IRequest<List<MenuPermissionModel>>;

        // Get MenuPermission By Id.
        public sealed record GetMenuPermissionByRoleQuery(int RoleId) : IRequest<List<MenuPermissionDto>>;

        // Get All Menu
        public sealed record DynamicMenuQuery() : IRequest<List<MenuItemModel>>;
    }
}

