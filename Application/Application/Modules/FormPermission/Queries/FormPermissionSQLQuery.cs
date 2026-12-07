using Entities.Enums;

namespace Application.Modules.FormPermission.Queries
{
    public class FormPermissionSQLQuery
    {

        private static string AdminConfig = DatabaseSchema.Config.ToString();
        private static string AdminSchema = DatabaseSchema.Admin.ToString();
        #region GET

        
public static string GetByRoleId => 
      $@"SELECT
        fp.*,
        f.DisplayName AS FormName,
        f.ParentId    AS ParentFormId
       FROM
        [{AdminSchema}].FormPermission AS fp
       INNER JOIN
        [{AdminConfig}].ClientForm AS f
        ON f.ID = fp.FormId
       WHERE
        fp.RoleId = @RoleId
";

   
public static string GetByRoleAndForm => 
      $@"SELECT
        fp.ID,
        fp.FormId,
        fp.IsEdit,
        fp.IsDelete,
        fp.IsView,
        fp.RoleId,
        cf.DisplayName AS FormName
       FROM
        [{AdminSchema}].FormPermission AS fp
       LEFT JOIN
        [{AdminConfig}].ClientForm AS cf
        ON fp.FormId = cf.ID
       WHERE
        fp.RoleId = @RoleId
        AND fp.FormId = @FormId
";

public static string GetAllForms => 
      $@"SELECT
          ID          AS FormId,
          DisplayName AS FormName,
          ParentId    AS ParentFormId
       FROM
          [{AdminConfig}].ClientForm
";

public static string GetAll => 
      $@"SELECT 
          * 
         FROM 
          [{AdminSchema}].FormPermission
";

        #endregion

        #region POST & PUT

       
public static string Create => 
      $@"INSERT INTO
        [{AdminSchema}].FormPermission
        (
            FormId,
            IsEdit,
            IsDelete,
            IsView,
            RoleId,
            FormName,
            CreatedBy,
            CreatedDate
        )
       VALUES
        (
            @FormId,
            @IsEdit,
            @IsDelete,
            @IsView,
            @RoleId,
            @FormName,
            @CreatedBy,
            @CreatedDate
        );

       SELECT
        CAST(SCOPE_IDENTITY() AS INT)
";

        
public static string Update => 
      $@"UPDATE
        [{AdminSchema}].FormPermission
       SET
         FormId   = @FormId,
         FormName = @FormName,
         IsEdit   = @IsEdit,
         IsDelete = @IsDelete,
         IsView   = @IsView
       WHERE
          ID = @ID
";

        #endregion

        #region DELETE

public static string Delete => 
      $@"DELETE
       FROM
        [{AdminSchema}].FormPermission
       WHERE
        (
            FormId = @FormId
            OR FormId IN @ChildFormIds
        )
        AND RoleId = @RoleId
";

public static string GetChildFormIds => 
      $@"SELECT
        ID
       FROM
        [{AdminConfig}].ClientForm
       WHERE
        ParentId = @FormId
";

public static string CheckFormExists => 
      $@"SELECT
        COUNT(1)
       FROM
        [{AdminConfig}].ClientForm
       WHERE
        ID = @FormId
";

public static string CheckPermissionExists => 
      $@"SELECT
        COUNT(1)
       FROM
        [{AdminSchema}].FormPermission
       WHERE
        FormId = @FormId
        AND RoleId = @RoleId
";

public static string CheckPermissionExistsForDelete => 
      $@"SELECT
        FormId,
        RoleId
       FROM
        [{AdminSchema}].FormPermission
       WHERE
        FormId = @FormId
        AND RoleId = @RoleId
";

        #endregion
    }
}