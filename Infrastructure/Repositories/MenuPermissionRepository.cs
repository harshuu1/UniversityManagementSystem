using Application.Modules.MenuPermission.Queries;
using Dapper;
using DTOs.MenuPermission;
using Entities.Models.Menu;
using Entities.Models.MenuPermission;
using Interfaces;
using static DapperDB.DapperDbContext;

namespace Repositories
{
    public class MenuPermissionRepository(DbContext context) : IMenuPermission
    {
        #region MEMBER VARIABLES
        private readonly DbContext _context = context;

        #endregion

        #region GET 
        public async Task<List<MenuPermissionModel>> GetAll()
        {
            using var connection = _context.CreateConnection();
            return (await connection.QueryAsync<MenuPermissionModel>(MenuPermissionSQLQuery.GetAllMenu)).ToList();
           
        }


        public async Task<List<MenuPermissionDto>> GetByRoleId(int id)
        {
            using var connection = _context.CreateConnection();
            return (await connection.QueryAsync<MenuPermissionDto>(MenuPermissionSQLQuery.GetMenuPermissionById,new { Id = id })).ToList();
            
        }
        public async Task<List<MenuItemModel>> GetDropdown()
        {
            using var connection = _context.CreateConnection();
            return (await connection.QueryAsync<MenuItemModel>(MenuPermissionSQLQuery.GetMenuDropdown)).ToList();
        }

        #endregion

        #region POST & PUT
        public async Task AddUpdatePermissions(MenuPermissionModel model)
        {
            using var connection = _context.CreateConnection();

            var existingMenuIds = (await connection.QueryAsync<int>(MenuPermissionSQLQuery.GetExistingMenuIds,new { RoleId = model.PermissionRoleId })).ToList();

            var toInsert = model.MenuIds.Except(existingMenuIds).ToList();
            var toDelete = existingMenuIds.Except(model.MenuIds).ToList();

            foreach (var menuId in toInsert)
            {
                await connection.ExecuteAsync(MenuPermissionSQLQuery.InsertMenuPermission, new { RoleId = model.PermissionRoleId, MenuId = menuId });
            }

            foreach (var menuId in toDelete)
            {
                await connection.ExecuteAsync(MenuPermissionSQLQuery.DeleteMenuPermission,new { RoleId = model.PermissionRoleId, MenuId = menuId });
            }
        }

        #endregion
    }
}