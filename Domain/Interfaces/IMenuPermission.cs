using DTOs.MenuPermission;
using Entities.Models.Menu;
using Entities.Models.MenuPermission;

namespace Interfaces
{
    public interface IMenuPermission
    {
        Task<List<MenuPermissionModel>> GetAll();
        Task<List<MenuPermissionDto>> GetByRoleId(int id);
        Task<List<MenuItemModel>> GetDropdown();
        Task AddUpdatePermissions(MenuPermissionModel model);
       
    }
}
