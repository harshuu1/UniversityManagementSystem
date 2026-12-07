using static Application.Modules.MenuPermission.Queries.MenuPermissionQueries;
using Entities.Models.Menu;
using Interfaces;
using MediatR;

namespace Application.Modules.MenuPermission.Handler
{
    public class GetAllMenuHandler(IMenuPermission menuPermission) : IRequestHandler<DynamicMenuQuery, List<MenuItemModel>>
    {
        private readonly IMenuPermission _menuPermission = menuPermission;

        public async Task<List<MenuItemModel>> Handle(DynamicMenuQuery request, CancellationToken cancellationToken)
        {
            return await _menuPermission.GetDropdown();
        }
    }
}
