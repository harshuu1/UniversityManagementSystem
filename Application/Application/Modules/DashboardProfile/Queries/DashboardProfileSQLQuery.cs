
using Entities.Enums;

namespace Application.Modules.DashboardProfile.Queries
{
    public static class DashboardProfileSQLQuery
    {
        private static string AdminSchema = DatabaseSchema.Admin.ToString();
        #region GET
       
public static string GetAll => 
         $@" SELECT *
            FROM [{AdminSchema}].DashboardProfile";
public static string GetById => $@"
                -- 1. Profile
                SELECT 
                    Id,
                    Name,
                    Description
                FROM [{AdminSchema}].DashboardProfile
                WHERE Id = @Id;

               -- 2. Roles
                SELECT DISTINCT r.Id
                FROM [{AdminSchema}].[Role] r
                WHERE r.DashboardProfileId = @Id

                UNION ALL

                SELECT r2.Id
                FROM [{AdminSchema}].[Role] r2
                WHERE r2.Name = 'SuperAdmin'
                  AND @Id = 1;


                -- 3. Chart Configurations
                SELECT ChartConfigurationId
                FROM [{AdminSchema}].DashboardChartConfiguration
                WHERE DashboardProfileId = @Id;

                -- 4. KPIs (tiles)
                SELECT DISTINCT KpiId
                FROM [{AdminSchema}].TileLayout
                WHERE DashboardProfileId = @Id
                  AND KpiId IS NOT NULL;

                -- 5. Notifications (tiles)
                SELECT DISTINCT NotificationId
                FROM [{AdminSchema}].TileLayout
                WHERE DashboardProfileId = @Id
                  AND NotificationId IS NOT NULL;

                -- 6. Links
                SELECT LinkId
                FROM [{AdminSchema}].DashboardLink
                WHERE DashboardProfileId = @Id;

                -- 7. Notification Grids
                SELECT NotificationId
                FROM [{AdminSchema}].DashboardNotificationGrid
                WHERE DashboardProfileId = @Id;

                -- 8. KPI Grids
                SELECT KpiId
                FROM [{AdminSchema}].DashboardKpiGrid
                WHERE DashboardProfileId = @Id;
            ";

        public static string CheckDashboardProfileExists => 
       $@"SELECT COUNT(1)
             FROM [{AdminSchema}].DashboardProfile
             WHERE Name = @Name
             AND Id <> @Id";

        #endregion

        #region CREATE

        
public static string InsertDashboardProfile => 
       $@"INSERT INTO [{AdminSchema}].DashboardProfile
          (
              Name,
              Description,
              CreatedBy,
              CreatedDate
          )
          VALUES
          (
              @Name,
              @Description,
              @CreatedBy,
              @CreatedDate
          );
          
          SELECT CAST(SCOPE_IDENTITY() AS INT);";
        
public static string GetRoleDashboardProfileId => 
       $@"SELECT
          DashboardProfileId
          FROM [{AdminSchema}].[Role]
          WHERE Id = @Id";
public static string ClearTileLayoutRole => 
       $@"UPDATE [{AdminSchema}].TileLayout
            SET 
            RoleId = NULL
            WHERE RoleId = @RoleId AND DashboardProfileId = @OldProfileId";

public static string UpdateRoleDashboardProfile => 
       $@"UPDATE [{AdminSchema}].[Role]
            SET 
            DashboardProfileId = @DashboardProfileId
            WHERE Id = @RoleId";

        
public static string InsertDashboardChartConfiguration => 
       $@"INSERT INTO [{AdminSchema}].DashboardChartConfiguration
         (
             DashboardProfileId,
             ChartConfigurationId
         )
         VALUES
         (
             @DashboardProfileId,
             @Id
         )";
        
public static string InsertDashboardLink => 
       $@"INSERT INTO [{AdminSchema}].DashboardLink
          (
              DashboardProfileId,
              LinkId
          )
          VALUES
          (
              @DashboardProfileId,
              @Id
          )";
       
public static string InsertDashboardNotificationGrid => 
       $@"INSERT INTO [{AdminSchema}].DashboardNotificationGrid
          (
              DashboardProfileId,
              NotificationId
          )
          VALUES
          (
              @DashboardProfileId,
              @Id
          )";
        
public static string InsertDashboardKpiGrid => 
       $@"INSERT INTO [{AdminSchema}].DashboardKpiGrid
          (
              DashboardProfileId,
              KpiId
          )
          VALUES
          (
              @DashboardProfileId,
              @Id
          )";
      
public static string InsertTileLayout => 
       $@"INSERT INTO [{AdminSchema}].TileLayout
          (
              DashboardProfileId,
              ChartConfigurationId,
              NotificationId,
              KpiId,
              LinkId,
              Row,
              Col,
              RowSpan,
              ColSpan,
              DisplayOrder,
              UserId,
              RoleId,
              IsNotificationGrid,
              IsKpiGrid
          )
          VALUES
          (
              @DashboardProfileId,
              @ChartConfigurationId,
              @NotificationId,
              @KpiId,
              @LinkId,
              @Row,
              @Col,
              @RowSpan,
              @ColSpan,
              @DisplayOrder,
              NULL,
              @RoleId,
              @IsNotificationGrid,
              @IsKpiGrid
          );";
        #endregion

        #region UPDATE

public static string UpdateDashboardProfile => 
       $@"UPDATE [{AdminSchema}].DashboardProfile
                SET 
                Name = @Name,
                Description = @Description,
                ModifiedBy = @ModifiedBy,
                ModifiedDate = @ModifiedDate
               WHERE Id = @Id";


public static string AssignRoles => 
       $@"UPDATE [{AdminSchema}].[Role] 
              SET
              DashboardProfileId = @DashboardProfileId
              WHERE Id IN @RoleIds";

public static string DeleteDashboardChartConfiguration => 
       $@"DELETE 
                 FROM [{AdminSchema}].DashboardChartConfiguration 
                 WHERE DashboardProfileId = @Id";

public static string DeleteDashboardLink => 
       $@"DELETE
               FROM [{AdminSchema}].DashboardLink 
               WHERE DashboardProfileId = @Id";
public static string DeleteDashboardNotificationGrid => 
       $@"DELETE 
               FROM [{AdminSchema}].DashboardNotificationGrid 
               WHERE DashboardProfileId = @Id";

public static string DeleteDashboardKpiGrid => 
       $@"DELETE
                FROM [{AdminSchema}].DashboardKpiGrid 
                WHERE DashboardProfileId = @Id";

public static string DeleteTileLayoutOriginal => 
       $@"DELETE
                FROM [{AdminSchema}].TileLayout 
                WHERE DashboardProfileId = @DashboardProfileId AND OriginalTileId IS NOT NULL";
public static string DeleteTileLayoutBase => 
       $@"DELETE 
                FROM [{AdminSchema}].TileLayout 
                WHERE DashboardProfileId = @DashboardProfileId AND UserId IS NULL AND OriginalTileId IS NULL";

        #endregion

        #region DELETE

public static string DeleteTileLayout => 
       $@"DELETE 
             FROM [{AdminSchema}].TileLayout
             WHERE DashboardProfileId = @Id";
public static string DeleteDashboardProfile => 
       $@"DELETE 
               FROM [{AdminSchema}].DashboardProfile 
               WHERE Id = @Id";

public static string DeleteAllTileLayouts => 
       $@" DELETE 
                    FROM [{AdminSchema}].TileLayout 
                    WHERE DashboardProfileId = @DashboardProfileId AND UserId IS NULL AND OriginalTileId IS NULL";

        #endregion

        #region USAGE

public static string GetOldDashboardProfileIdForRole => 
       $@"SELECT DashboardProfileId 
               FROM [{AdminSchema}].[Role]
               WHERE Id = @Id";

        
public static string GetDashboardUsageCharts => 
        $@"SELECT
            c.DisplayName AS Name,
            'Chart' AS Type
            FROM [{AdminSchema}].DashboardChartConfiguration dcc
            INNER JOIN [{AdminSchema}].ChartConfiguration c
            ON dcc.ChartConfigurationId = c.Id
            WHERE dcc.DashboardProfileId = @dashboardId";


public static string GetDashboardUsageNotificationsFromTile => 
        $@"SELECT
               n.NotificationTitle AS Name,
               'Notification' AS Type
           FROM [{AdminSchema}].TileLayout tl
           INNER JOIN [{AdminSchema}].Notification n
               ON tl.NotificationId = n.Id
           WHERE tl.DashboardProfileId = @dashboardId
             AND tl.NotificationId IS NOT NULL";

public static string GetDashboardUsageLinks => 
        $@"SELECT
               l.Name AS Name,
               'Link' AS Type
           FROM [{AdminSchema}].DashboardLink dl
           INNER JOIN [{AdminSchema}].Link l
               ON dl.LinkId = l.Id
           WHERE dl.DashboardProfileId = @dashboardId";


public static string GetDashboardUsageKpisFromTile => 
         $@"SELECT
               k.DisplayName AS Name,
               'KPI' AS Type
           FROM [{AdminSchema}].TileLayout tl
           INNER JOIN [{AdminSchema}].Kpi k
               ON tl.KpiId = k.Id
           WHERE tl.DashboardProfileId = @dashboardId
             AND tl.KpiId IS NOT NULL";

public static string GetDashboardUsageRoles => 
         $@"SELECT
                r.Name AS Name,
                'Role' AS Type
            FROM [{AdminSchema}].[Role] r
            WHERE r.DashboardProfileId = @dashboardId";


public static string GetDashboardUsageNotificationGrid => 
         $@"SELECT 
                n.NotificationTitle AS Name,
                'NotificationGrid' AS Type
            FROM [{AdminSchema}].DashboardNotificationGrid dng
            INNER JOIN [{AdminSchema}].Notification n 
                ON dng.NotificationId = n.Id
            WHERE dng.DashboardProfileId = @dashboardId";
        
public static string GetDashboardUsageKpiGrid => 
         $@"SELECT
                  k.DisplayName AS Name,
                  'KpiGrid' AS Type
              FROM [{AdminSchema}].DashboardKpiGrid dkg
              INNER JOIN [{AdminSchema}].Kpi k
                  ON dkg.KpiId = k.Id
              WHERE dkg.DashboardProfileId = @dashboardId";
        #endregion
    }
}
