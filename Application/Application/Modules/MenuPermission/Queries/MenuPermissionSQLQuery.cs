using Entities.Enums;

namespace Application.Modules.MenuPermission.Queries
{
    public class MenuPermissionSQLQuery
    {

        private static string AdminConfig = DatabaseSchema.Config.ToString();
        private static string AdminSchema = DatabaseSchema.Admin.ToString();
        #region GET

public static string GetAllMenu =>
         $@"SELECT
                *
                FROM
                [{AdminSchema}].MenuPermission
";
public static string GetMenuPermissionById =>
         $@"SELECT
               *
               FROM
               [{AdminSchema}].MenuPermission
               WHERE
               PermissionRoleId = @Id
";

public static string GetMenuDropdown =>
        $@"SELECT
               ID,
               Name,
               ParentID,
               FormPath,
               MenuIcon
               FROM
               [{AdminConfig}].ClientMenu
               ORDER BY ISNULL(IsClientMenu, 0), InOrder, ParentID, ID
";
public static string GetExistingMenuIds =>
        $@"SELECT
               MenuId
               FROM
               [{AdminSchema}].MenuPermission
               WHERE
               PermissionRoleId = @RoleId
";

        #endregion

        #region POST & PUT

public static string InsertMenuPermission =>
        $@"INSERT INTO
              [{AdminSchema}].MenuPermission
              (
                  PermissionRoleId,
                  MenuId
              )
          VALUES
              (
                  @RoleId,
                  @MenuId
                    );

          SELECT
              CAST(SCOPE_IDENTITY() AS INT);
";

        #endregion

        #region DELETE
public static string DeleteMenuPermission =>
         $@"DELETE
             FROM
                 [{AdminSchema}].MenuPermission
             WHERE
                 PermissionRoleId = @RoleId
                 AND MenuId = @MenuId
";

        #endregion
    }
}
