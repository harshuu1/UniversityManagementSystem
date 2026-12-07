using Application.Modules.DynamicMenu.Queries;
using Dapper;
using DTOs.DynamicMenu;
using Entities.Enums;
using Entities.Models.Auth;
using Interfaces;
using static DapperDB.DapperDbContext;

namespace Repositories
{
    public class DynamicMenuRepository(DbContext context, UserInfo userInfo) : IDynamicMenu
    {
        #region Member Variables

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        #region Get Menu


        public async Task<List<MenuDTO>> GetMenu()
        {
            using var connection = _context.CreateConnection();

            // Get admin flag only ONCE
            bool isAdmin = await connection.ExecuteScalarAsync<bool>(DynamicMenuSQLQuery.GetAdminRoles, new { _userInfo.RoleId });

            // Build SQL based on admin / non-admin

            string query = isAdmin ? DynamicMenuSQLQuery.GetAdminMenus : DynamicMenuSQLQuery.GetNonAdminMenus;

            // Execute menu query
            var dbMenus = (await connection.QueryAsync<MenuItemDTO>(query, new { _userInfo.RoleId })).ToList();

            // Fetch reports and categories
            var reports = await GetReportsByRoleForAPI(_userInfo.RoleId ?? 0);
            var categories = await GetReportCategoriesByRoleForAPI(_userInfo.RoleId ?? 0);

            // Build lookup for fast tree mapping
            var lookup = dbMenus.ToLookup(m => m.ParentID);

            // Recursive tree builder optimized
            List<MenuDTO> BuildTree(int? parentId) =>
                lookup[parentId]
                    .Where(m => !m.Name!.Equals("Reports", StringComparison.OrdinalIgnoreCase))
                    .Select(m => new MenuDTO
                    {
                        Id = m.ID,
                        Text = m.Name ?? "",
                        Icon = m.MenuIcon ?? "",
                        IconPath = ConvertToWebPath(m.IconPath),
                        ParentId = m.ParentID,
                        FormPath = GetFormPath(m),
                        Items = BuildTree(m.ID)
                    }).ToList();

            // Final menu result (root)
            var result = BuildTree(null);

            bool shouldShowReports = false;

            if (_userInfo.RoleId == (int)RoleTypeEnums.Superadmin)
            {
                var reportsMenu = dbMenus.FirstOrDefault(x => x.Name.Equals("Reports", StringComparison.OrdinalIgnoreCase));
                shouldShowReports = reportsMenu != null && reports.Any();
            }
            else // Non-Admin
            {
                shouldShowReports = reports.Any();
            }

            if (shouldShowReports)
            {
                var reportsMenuItem = CreateHierarchicalReportsMenu(reports, categories);
                int masterIndex = result.FindIndex(x => x.Text.Equals("Master", StringComparison.OrdinalIgnoreCase));
                if (masterIndex >= 0)
                    result.Insert(masterIndex, reportsMenuItem);
                else
                    result.Add(reportsMenuItem);
            }

            return result;
        }

        #endregion

        #region Helper Method
        private string ConvertToWebPath(string? iconPath)
        {
            if (string.IsNullOrWhiteSpace(iconPath)) return "";


            return iconPath.Replace(@"C:\Uploads\", "/Uploads/").Replace("\\", "/");
        }
        private string GetFormPath(MenuItemDTO m)
        {
            bool hasImport = m.ImportProfile.HasValue && !string.IsNullOrWhiteSpace(m.ImportProfilePath);

            // If import profile enabled
            if (hasImport)
            {
                return !string.IsNullOrWhiteSpace(m.FormPath) ? m.FormPath : $"/ImportProfile/ImportProfileList?TableId={m.TableId}";
            }

            // Otherwise, normal
            return m.FormPath ?? "";
        }

        private async Task<List<ReportItemDTO>> GetReportsByRoleForAPI(int roleId)
        {
            using var connection = _context.CreateConnection();

            string query = _userInfo.RoleId == (int)RoleTypeEnums.Superadmin ? DynamicMenuSQLQuery.GetAdminReports : DynamicMenuSQLQuery.GetUserReports;

            return (await connection.QueryAsync<ReportItemDTO>(query, new { _userInfo.RoleId })).ToList();
        }

        private async Task<List<ReportCategoryDTO>> GetReportCategoriesByRoleForAPI(int roleId)
        {
            using var conn = _context.CreateConnection();

            string query = _userInfo.RoleId == (int)RoleTypeEnums.Superadmin ? DynamicMenuSQLQuery.GetAdminReportCategories : DynamicMenuSQLQuery.GetUserReportCategories;

            return (await conn.QueryAsync<ReportCategoryDTO>(query, new { _userInfo.RoleId })).ToList();
        }

        private MenuDTO CreateHierarchicalReportsMenu(List<ReportItemDTO> reports, List<ReportCategoryDTO> categories)
        {
            var root = new MenuDTO
            {
                Id = 999999,
                Text = "Reports",
                Icon = "/Icon/report.svg",
                FormPath = "",
                Items = []
            };

            BuildReportCategoryMenuRecursive(root.Items, categories, reports, null, 1000000);
            return root;
        }

        private void BuildReportCategoryMenuRecursive(List<MenuDTO> menuItems, List<ReportCategoryDTO> categories, List<ReportItemDTO> reports, int? parentCategoryId, int baseId)
        {
            var currentCategories = categories
                .Where(c => c.ParentId == parentCategoryId)
                .OrderBy(c => c.Name)
                .ToList();

            foreach (var cat in currentCategories)
            {
                var catReports = reports.Where(r => r.ReportCategoryId == cat.ID).OrderBy(r => r.Name).ToList();

                bool hasChildren = categories.Any(c => c.ParentId == cat.ID);
                bool accessible = HasAccessibleContentForAPI(cat.ID, categories, reports);

                if (!accessible) continue;

                var menu = new MenuDTO
                {
                    Id = baseId + cat.ID,
                    Text = cat.Name,
                    Icon = "/Icon/folder.svg",
                    ParentId = parentCategoryId == null ? 999999 : baseId + parentCategoryId.Value,
                    Items = []
                };

                if (hasChildren)
                    BuildReportCategoryMenuRecursive(menu.Items, categories, reports, cat.ID, baseId);

                foreach (var report in catReports)
                {
                    menu.Items.Add(new MenuDTO
                    {
                        Id = -report.ID,
                        Text = report.Name,
                        Icon = "/Icon/report-file.svg",
                        ParentId = menu.Id,
                        FormPath = $"TelerikReports/ViewReport?reportName={Uri.EscapeDataString((report.FileName ?? report.Name) ?? string.Empty)}",
                        Items = []
                    });
                }

                menuItems.Add(menu);
            }

            if (parentCategoryId == null)
            {
                var uncategorized = reports
                    .Where(r => r.ReportCategoryId == null || !categories.Any(c => c.ID == r.ReportCategoryId))
                    .OrderBy(r => r.Name)
                    .ToList();

                foreach (var rep in uncategorized)
                {
                    menuItems.Add(new MenuDTO
                    {
                        Id = -rep.ID,
                        Text = rep.Name,
                        Icon = "/Icon/report-file.svg",
                        ParentId = 999999,
                        FormPath = $"TelerikReports/ViewReport?reportName={Uri.EscapeDataString((rep.FileName ?? rep.Name) ?? string.Empty)}",
                        Items = []
                    });
                }
            }
        }

        private bool HasAccessibleContentForAPI(int categoryId, List<ReportCategoryDTO> categories, List<ReportItemDTO> reports)
        {
            if (reports.Any(r => r.ReportCategoryId == categoryId))
                return true;

            foreach (var child in categories.Where(c => c.ParentId == categoryId))
                if (HasAccessibleContentForAPI(child.ID, categories, reports))
                    return true;

            return false;
        }

        #endregion

        #region Get Form Permission

        public async Task<IEnumerable<RoleFormPermissionDTO>> GetFormPermissionByRoleId()
        {
            using (var connection = _context.CreateConnection())
            {
                // full access for super admin
                if (_userInfo.RoleId == (int)RoleTypeEnums.Superadmin)
                {
                    return await connection.QueryAsync<RoleFormPermissionDTO>(DynamicMenuSQLQuery.FormPermissionsForSuperAdmin, new { _userInfo.RoleId });
                }

                // if role is marked as Administrator in Role table
                var isAdmin = await connection.ExecuteScalarAsync<bool>(DynamicMenuSQLQuery.GetAdminRoles, new {_userInfo.RoleId });

                if (isAdmin)
                {
                    // Role has IsAdministrator = 1 → full access
                    return await connection.QueryAsync<RoleFormPermissionDTO>(DynamicMenuSQLQuery.FormPermissionsForAdmin, new { _userInfo.RoleId });
                }

                // Normal roles fetch actual permissions
                return await connection.QueryAsync<RoleFormPermissionDTO>(DynamicMenuSQLQuery.FormPermissionsForUser, new {_userInfo.RoleId });
            }
        }

        public async Task<IEnumerable<RedirectPermissionDTO>> GetRedirectPermissionByRoleId()
        {
            using var connection = _context.CreateConnection();

            if (_userInfo.RoleId == (int)RoleTypeEnums.Superadmin)
            {
                return await connection.QueryAsync<RedirectPermissionDTO>(DynamicMenuSQLQuery.RedirectPermissionsForAdmin);
            }
            else
            {
                return await connection.QueryAsync<RedirectPermissionDTO>(DynamicMenuSQLQuery.RedirectPermissionsForUser, new {_userInfo.RoleId});
            }
        }


        #endregion

        #endregion
    }
}