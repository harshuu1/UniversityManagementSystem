using DTOs.DynamicMenu;

namespace Interfaces
{
    public interface IDynamicMenu
    {
        Task<List<MenuDTO>> GetMenu();
        Task<IEnumerable<RoleFormPermissionDTO>> GetFormPermissionByRoleId();
        Task<IEnumerable<RedirectPermissionDTO>> GetRedirectPermissionByRoleId();
    }
}