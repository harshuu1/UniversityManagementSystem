using Entities.Enums;

namespace Application.Modules.Role.Queries
{
    public class RoleSQLQuery
    {
        private static string AdminSchema = DatabaseSchema.Admin.ToString();
        private static string AdminConfig = DatabaseSchema.Config.ToString();

        #region GET

        
public static string GetById => 
           $@"SELECT *
                FROM [{AdminSchema}].Role
                WHERE Id = @Id
";
        
public static string GetByIds => 
            $@"SELECT *
                  FROM [{AdminSchema}].Role
                  WHERE Id IN @Ids
";
        
public static string GetRoleDropdown => 
            $@"SELECT
                   Id,
                   Name
                   FROM [{AdminSchema}].Role
                   WHERE Id != 1
";
        
public static string GetAll => 
            $@"SELECT *
                   FROM [{AdminSchema}].Role
";

        
public static string GetRoleUsers => 
            $@"SELECT
                        u.FirstName AS Name,
                        'User' AS Type
                        FROM [{AdminSchema}].AppUser u
                        WHERE u.RoleId = @RoleId;
";

        
        public static string GetRoleFormPermissions =>
                   $@"SELECT 
                      fp.FormName AS Name,
                      'FormPermission' AS Type
                     FROM [{AdminSchema}].FormPermission fp
                     WHERE fp.RoleId = @roleId
                     ORDER BY fp.FormName";
        
                                                       
public static string GetRoleMenuPermissions =>
           $@"SELECT 
                  cm.Name,
                  'MenuPermission' AS Type
              FROM [{AdminSchema}].MenuPermission mp
              JOIN [{AdminConfig}].ClientMenu cm 
                  ON mp.MenuId = cm.Id
              WHERE mp.PermissionRoleId = @roleId
              ORDER BY cm.Name";
        
public static string GetRoleReports => 
           $@"SELECT
                   r.Name AS Name,
                   'Report' AS Type
                    FROM [{AdminSchema}].Report r
                    INNER JOIN [{AdminSchema}].ReportRole rr
                   ON rr.ReportId = r.Id
                   WHERE rr.RoleId = @RoleId;
";
        
public static string CheckRoleExists => 
          $@"SELECT COUNT(1)
                 FROM [{AdminSchema}].Role
                 WHERE Name = @Name
                 AND Id <> @Id;";
        #region Filteration Query
        
public static string CountQuery => 
          $@"SELECT COUNT(*)
                   FROM [{AdminSchema}].Role R
                   INNER JOIN [{AdminSchema}].DashboardProfile D
                   ON D.Id = R.DashboardProfileId
                   WHERE R.Id <> 1";

public static string BaseQuery =>
          $@"SELECT
                    R.ID,
                    R.Name,
                    D.Name AS DashboardProfileName
                    FROM [{AdminSchema}].Role R
                    INNER JOIN [{AdminSchema}].DashboardProfile D
                    ON D.Id = R.DashboardProfileId
                    WHERE R.Id != 1
";
        #endregion Filteration Query

        #endregion

        #region POST & PUT

        public static string Create => 
          $@"INSERT INTO [{AdminSchema}].Role
                     (
                         Name,
                         Description,
                         IsAdministrator,
                         DashboardProfileId,
                         CreatedBy,
                         CreatedDate
                     )
                     VALUES
                     (
                         @Name,
                         @Description,
                         @IsAdministrator,
                         @DashboardProfileId,
                         @CreatedBy,
                         @CreatedDate
                     );
                     
                     SELECT CAST(SCOPE_IDENTITY() AS INT);";

       
public static string CloneTilesFromExistingRole => 
          $@"INSERT INTO [{AdminSchema}].TileLayout
                 (
                     DashboardProfileId,
                     ChartConfigurationId,
                     [Row],
                     [Col],
                     [RowSpan],
                     [ColSpan],
                     [DisplayOrder],
                     [UserId],
                     [NotificationId],
                     [KpiId],
                     [IsNotificationGrid],
                     [IsKpiGrid],
                     [RoleId],
                     [OriginalTileId],
                     [LinkId],
                     [CreatedBy],
                     [CreatedDate]
                 )
                 SELECT
                     DashboardProfileId,
                     ChartConfigurationId,
                     [Row],
                     [Col],
                     [RowSpan],
                     [ColSpan],
                     [DisplayOrder],
                     [UserId],
                     [NotificationId],
                     [KpiId],
                     [IsNotificationGrid],
                     [IsKpiGrid],
                     @NewRoleId,
                     NULL,
                     [LinkId],
                     @CreatedBy,
                     GETUTCDATE()
                 FROM [{AdminSchema}].TileLayout
                 WHERE DashboardProfileId = @DashboardProfileId
                   AND RoleId = @SourceRoleId;";


        
public static string CloneTilesFromBaseDashboard => 
          $@"INSERT INTO [{AdminSchema}].TileLayout
               (
                   DashboardProfileId,
                   ChartConfigurationId,
                   [Row],
                   [Col],
                   [RowSpan],
                   [ColSpan],
                   [DisplayOrder],
                   [UserId],
                   [NotificationId],
                   [KpiId],
                   [IsNotificationGrid],
                   [IsKpiGrid],
                   [RoleId],
                   [OriginalTileId],
                   [LinkId],
                   [CreatedBy],
                   [CreatedDate]
               )
               SELECT
                   DashboardProfileId,
                   ChartConfigurationId,
                   [Row],
                   [Col],
                   [RowSpan],
                   [ColSpan],
                   [DisplayOrder],
                   [UserId],
                   [NotificationId],
                   [KpiId],
                   [IsNotificationGrid],
                   [IsKpiGrid],
                   @NewRoleId,
                   NULL,
                   [LinkId],
                   @CreatedBy,
                   GETUTCDATE()
               FROM [{AdminSchema}].TileLayout
               WHERE DashboardProfileId = @DashboardProfileId
                 AND RoleId IS NULL
                 AND OriginalTileId IS NULL;";

       
public static string GetSourceRoleIdForDashboard => 
         $@"SELECT TOP 1
               RoleId
               FROM [{AdminSchema}].TileLayout
              WHERE DashboardProfileId = @DashboardProfileId
              AND RoleId IS NOT NULL;
";

public static string Update =>
        $@"UPDATE [{AdminSchema}].Role
                  SET
                  Name = @Name,
                  Description = @Description,
                  IsAdministrator = @IsAdministrator,
                  DashboardProfileId = @DashboardProfileId,
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate
                  WHERE Id = @Id;";

       
        public static string GetCurrentRoleDetails =>
                $@"SELECT
                 Id,
                 Name,
                 IsAdministrator,
                 DashboardProfileId
                 FROM [{AdminSchema}].Role
                 WHERE Id = @Id";



        public static string UpdateRoleInfo =>
       $@"UPDATE [{AdminSchema}].Role
             SET
             Name = @Name,
             Description = @Description,
             IsAdministrator = @IsAdministrator,
             DashboardProfileId = @DashboardProfileId,
             ModifiedBy = @ModifiedBy,
             ModifiedDate = @ModifiedDate
             WHERE Id = @Id;";
       
public static string DeleteTilesByRoleId =>
       $@"DELETE
                 FROM [{AdminSchema}].TileLayout
                 WHERE RoleId = @RoleId;";
        //public static string GetBaseTileCount => @"SELECT COUNT(1)  FROM TileLayout WHERE DashboardProfileId = @DashboardProfileId  AND RoleId IS NULL";

        //public static string UpdateBaseTiles => @" UPDATE TileLayout SET RoleId = @RoleId, ModifiedBy = @ModifiedBy,ModifiedDate = GETUTCDATE()
        //                                         WHERE DashboardProfileId = @DashboardProfileId AND RoleId IS NULL";

      
public static string DeleteFormPermissions =>
       $@"DELETE
                 FROM [{AdminSchema}].FormPermission
                 WHERE RoleId = @RoleId;";
       
public static string DeleteMenuPermissions =>
        $@"DELETE
                  FROM [{AdminSchema}].MenuPermission
                  WHERE PermissionRoleId = @RoleId;";

      
public static string DeleteUserTokens => 
       $@"DELETE
                 FROM [{AdminSchema}].UserSessions
                 WHERE UserId IN
                 (
                     SELECT Id
                     FROM [{AdminSchema}].[AppUser]
                     WHERE RoleId = @RoleId
                 );";
        #endregion

        #region DELETE

public static string NullifyTileRole =>
       $@"UPDATE [{AdminSchema}].TileLayout
              SET RoleId = NULL
              WHERE RoleId = @Id;";

       
public static string DeleteRole =>
       $@"DELETE
             FROM [{AdminSchema}].Role
             WHERE Id = @Id;";

        #endregion
    }
}
