using Entities.Enums;

namespace Application.Modules.DynamicMenu.Queries
{
    public class DynamicMenuSQLQuery
    {
        public static string AdminSchema = DatabaseSchema.Admin.ToString();
        public static string ConfigSchema = DatabaseSchema.Config.ToString();
        #region GET

        #region GetMenu
        public static string GetAdminRoles =>
          $@"SELECT IsAdministrator
             FROM [{AdminSchema}].[Role]
             WHERE Id = @RoleId";

        public static string GetAdminMenus =>
            $@"SELECT
                    m.ID,
                    m.Name,
                    m.ParentID,
                    m.FormPath,
                    m.MenuIcon,
                    m.IconPath,
                    m.InOrder,
                    m.IsClientMenu,
                    m.ImportProfile,
                    m.ImportProfilePath,
                    m.TableId,
                    ISNULL(m.IsCardView, 0) AS IsCardView
               FROM [{ConfigSchema}].ClientMenu m
               ORDER BY ISNULL(m.IsClientMenu, 0), m.InOrder, m.ParentID, m.ID";

        public static string GetNonAdminMenus =>
            $@"SELECT
                    m.ID,
                    m.Name,
                    m.ParentID,
                    m.FormPath,
                    m.MenuIcon,
                    m.IconPath,
                    m.InOrder,
                    m.IsClientMenu,
                    m.ImportProfile,
                    m.ImportProfilePath,
                    m.TableId,
                    ISNULL(m.IsCardView, 0) AS IsCardView
               FROM [{ConfigSchema}].ClientMenu m
               INNER JOIN [{AdminSchema}].MenuPermission mp
                   ON mp.MenuId = m.ID
               WHERE mp.PermissionRoleId = @RoleId
               ORDER BY ISNULL(m.IsClientMenu, 0), m.InOrder, m.ParentID, m.ID";

        #endregion

        #region GetFormPermissionByRoleId

        public static string FormPermissionsForSuperAdmin =>
            $@"SELECT
                    f.ID AS FormId,
                    f.Name AS FormName,
                    f.ParentId AS ParentFormId,
                    1 AS IsView,
                    1 AS IsEdit,
                    1 AS IsDelete,
                    @RoleId AS RoleId
               FROM [{ConfigSchema}].ClientForm f";

        public static string FormPermissionsForAdmin =>
            $@"SELECT
                    f.ID AS FormId,
                    f.Name AS FormName,
                    f.ParentId AS ParentFormId,
                    1 AS IsView,
                    1 AS IsEdit,
                    1 AS IsDelete,
                    @RoleId AS RoleId
               FROM [{ConfigSchema}].ClientForm f";

        public static string FormPermissionsForUser =>
            $@"SELECT
                    f.ID AS FormId,
                    f.Name AS FormName,
                    f.ParentId AS ParentFormId,
                    fp.IsView,
                    fp.IsEdit,
                    fp.IsDelete
               FROM [{ConfigSchema}].ClientForm f
               INNER JOIN [{AdminSchema}].FormPermission fp
                   on fp.Formid=f.id
               WHERE RoleId = @RoleId";

        #endregion

        #region GetRedirectPermission

        public static string RedirectPermissionsForAdmin =>
          $@"SELECT
                   1 AS IsPermission,
                   FormPath
             FROM [{ConfigSchema}].ClientMenu
             WHERE FormPath IS NOT NULL";

        public static string RedirectPermissionsForUser =>
             $@"SELECT
                      distinct 1 AS IsPermission,
                      M.FormPath
                FROM [{AdminSchema}].AppUser A
                INNER JOIN [{AdminSchema}].[Role] R
                   on R.ID = A.RoleId
                LEFT JOIN [{AdminSchema}].MenuPermission MP
                   ON MP.PermissionRoleId = R.ID
                INNER JOIN [{ConfigSchema}].ClientMenu M
                   ON M.ID = MP.MenuId
                LEFT JOIN [{AdminSchema}].FormPermission FP
                   ON FP.RoleId = R.ID
                WHERE A.RoleId = @roleId";
        #endregion

        #region Helper Queries

        public static string GetAdminReports =>
            $@"SELECT
                    r.ID,
                    r.Name,
                    r.Description,
                    r.FileName,
                    r.ReportCategoryId
               FROM [{AdminSchema}].Report r
               ORDER BY r.Name";

        public static string GetUserReports =>
             $@"SELECT
                    DISTINCT r.ID,
                    r.Name,
                    r.Description,
                    r.FileName,
                    r.ReportCategoryId
                FROM [{AdminSchema}].Report r
                INNER JOIN [{AdminSchema}].ReportRole rr
                    ON rr.ReportId = r.ID
                WHERE rr.RoleId = @RoleId
                ORDER BY r.Name";
        public static string GetAdminReportCategories =>
            $@"SELECT
                    DISTINCT rc.ID,
                    rc.Name,
                    rc.Description,
                    rc.ParentId
               FROM [{AdminSchema}].ReportCategory rc
               ORDER BY rc.ParentId, rc.Name";
        public static string GetUserReportCategories =>
            $@"WITH Accessible AS (
                SELECT
                     DISTINCT rc.ID,
                     rc.Name,
                     rc.Description,
                     rc.ParentId
                FROM [{AdminSchema}].ReportCategory rc
                INNER JOIN [{AdminSchema}].Report r
                    ON r.ReportCategoryId = rc.ID
                INNER JOIN [{AdminSchema}].ReportRole rr
                    ON rr.ReportId = r.ID
                WHERE rr.RoleId = @RoleId
            ),
            Hierarchy AS (
                SELECT *
                FROM Accessible
                UNION ALL
                SELECT
                      p.ID,
                      p.Name,
                      p.Description,
                      p.ParentId
                FROM [{AdminSchema}].ReportCategory p
                INNER JOIN Hierarchy h
                    ON p.ID = h.ParentId
            )
            SELECT DISTINCT *
            FROM Hierarchy
            ORDER BY ParentId, Name";
        #endregion

        #endregion

    }
}
