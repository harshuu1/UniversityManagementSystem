using Entities.Enums;

namespace Application.Modules.TileLayout.Queries
{
    public class TileLayoutSQLQuery
    {
        private static string AdminSchema = DatabaseSchema.Admin.ToString();
        #region Get
public static string GetFirstRoleIdForDashboard => 
                    $@"SELECT TOP 1 [Id]
                               FROM [{AdminSchema}]. [Role]
                               WHERE [DashboardProfileId] = @DashboardId
                               ORDER BY [Id] ASC;";

public static string GetLayoutsBase => 
                    $@"SELECT 
                             TL.*, 
                             CASE WHEN TL.RoleId IS NOT NULL THEN TL.RoleId ELSE R.Id END AS RoleId,
                             K.KPITitle AS KpiName,
                             K.DisplayName AS DisplayName,     
                             N.[Notification] AS NotificationName,
                             N.NotificationTitle AS NotificationTitle, 
                             CC.DisplayName AS ChartName,
                             PDN.DynamicQuery,
                             PDK.DynamicQuery AS KPIQuery,
                             L.[Name] AS LinkName,                
                             L.[Url] AS LinkUrl,                     
                             L.ToolTip AS LinkToolTip,
                             K.GoalValue, 
                             K.Threshold,
                             R.IsAdministrator,
                             (SELECT STRING_AGG(CAST(KpiId AS VARCHAR), ',') 
                              FROM [{AdminSchema}].DashboardKpiGrid 
                              WHERE DashboardProfileId = TL.DashboardProfileId) AS GridKpiIds,
                             (SELECT STRING_AGG(CAST(NotificationId AS VARCHAR), ',') 
                              FROM [{AdminSchema}].DashboardNotificationGrid 
                              WHERE DashboardProfileId = TL.DashboardProfileId) AS GridNotificationIds
                         FROM [{AdminSchema}].TileLayout TL
                         LEFT JOIN [{AdminSchema}].[Role] R 
                             ON R.DashboardProfileId = TL.DashboardProfileId 
                             AND (R.Id = TL.RoleId OR TL.RoleId IS NULL)
                         LEFT JOIN [{AdminSchema}].DashboardProfile DP ON DP.Id = R.DashboardProfileId
                         LEFT JOIN [{AdminSchema}]. [Notification] N ON N.Id = TL.NotificationId
                         LEFT JOIN [{AdminSchema}]. PredefinedQueries PDN ON PDN.ID = N.PredefinedQueryId
                         LEFT JOIN [{AdminSchema}].ChartConfiguration CC ON CC.Id = TL.ChartConfigurationId
                         LEFT JOIN [{AdminSchema}]. Kpi K ON K.Id = TL.KpiId
                         LEFT JOIN [{AdminSchema}].PredefinedQueries PDK ON PDK.ID = K.PredefinedQueryId
                         LEFT JOIN [{AdminSchema}].Link L ON L.Id = TL.LinkId";

public static string GetLayoutsForAdministrator => 
                    $@" WHERE TL.DashboardProfileId = (
                                SELECT COALESCE(
                                    (SELECT TOP 1 DashboardProfileId FROM [{AdminSchema}].[Role] WHERE Id = @RoleId),
                                    1
                                )
                            )
                          AND (R.Id = @RoleId OR R.Id IS NULL)
                          AND (
                                TL.UserId = @UserId
                                OR (TL.UserId IS NULL AND (TL.RoleId = @RoleId OR TL.RoleId IS NULL))
                          )
                          ORDER BY 
                              CASE WHEN TL.UserId = @UserId THEN 0 ELSE 1 END, 
                              CASE WHEN TL.RoleId = @RoleId THEN 0 ELSE 1 END,
                              TL.DisplayOrder,
                              TL.Id;";

       
public static string GetTileById => 
                    $@"SELECT TOP 1 *
                             FROM [{AdminSchema}].TileLayout
                             WHERE Id = @Id";

public static string GetTileByOriginalTileId => 
                    $@"SELECT TOP 1 * 
                             FROM [{AdminSchema}].TileLayout 
                             WHERE OriginalTileId = @Original AND UserId = @UserId";

public static string GetUserTileCount => 
                    $@"SELECT COUNT(*) 
                           FROM [{AdminSchema}].TileLayout 
                           WHERE UserId = @UserId 
                           AND DashboardProfileId = @DashboardProfileId";

public static string GetDefaultTilesForDashboard => 
                     $@"SELECT *
                        FROM (
                            SELECT *,
                                   ROW_NUMBER() OVER (
                                       PARTITION BY DashboardProfileId,
                                                    ISNULL(ChartConfigurationId, 0),
                                                    ISNULL(NotificationId, 0),
                                                    ISNULL(KpiId, 0),
                                                    ISNULL(LinkId, 0),
                                                    CAST(ISNULL(IsNotificationGrid, 0) AS INT),
                                                    CAST(ISNULL(IsKpiGrid, 0) AS INT)
                                       ORDER BY CASE WHEN RoleId = @RoleId THEN 0 WHEN RoleId IS NULL THEN 1 ELSE 2 END, Id
                                   ) AS rn
                            FROM [{AdminSchema}].TileLayout
                            WHERE DashboardProfileId = @DashboardProfileId
                              AND UserId IS NULL
                              AND (RoleId = @RoleId OR RoleId IS NULL OR @RoleId = 0)
                        ) T
                        WHERE T.rn = 1
                        ORDER BY T.DisplayOrder, T.Id";
public static string GetUserTileByIdOrOriginal => 
                     $@"SELECT TOP 1 *
                            FROM [{AdminSchema}].TileLayout 
                            WHERE (Id = @Id AND UserId = @UserId) OR (OriginalTileId = @Id AND UserId = @UserId)";

public static string CheckUserHasTiles => 
                    $@"SELECT COUNT(*)
                         FROM [{AdminSchema}].TileLayout 
                         WHERE UserId = @UserId
                           AND DashboardProfileId = @DashboardProfileId";

        #endregion

        #region Post

        #region Swap Tile Order

       
public static string GetTilesForSwap => 
                   $@"SELECT
                        Id,
                        DisplayOrder,
                        DashboardProfileId,
                        RoleId
                       FROM [{AdminSchema}].TileLayout
                       WHERE Id IN (@A, @B)
                       AND UserId IS NULL";

public static string GetDistinctRoleIdsForDashboard => 
                   $@"SELECT DISTINCT RoleId
                        FROM [{AdminSchema}].TileLayout
                        WHERE DashboardProfileId = @DashboardProfileId";

public static string GetRoleTilesForSwap => 
                   $@"SELECT Id, DisplayOrder
                          FROM  [{AdminSchema}].TileLayout
                          WHERE DashboardProfileId = @DashboardProfileId
                          AND ((@RoleId IS NULL AND RoleId IS NULL) OR RoleId = @RoleId)
                          AND DisplayOrder IN (@Order1, @Order2)
                          AND UserId IS NULL";

       
public static string GetTileDisplayOrdersForSwap => 
                   $@"SELECT
                          Id,
                          DisplayOrder
                          FROM [{AdminSchema}].TileLayout
                          WHERE Id IN (@A, @B)";

        #endregion

        #region Save Layout

      
public static string GetTileInfoForPreview => 
                  $@"SELECT
                         DashboardProfileId,
                         RoleId,
                         ChartConfigurationId,
                         NotificationId,
                         KpiId,
                         LinkId,
                         IsNotificationGrid,
                         IsKpiGrid,
                         DisplayOrder
                         FROM [{AdminSchema}].TileLayout
                         WHERE Id = @Id
                         AND UserId IS NULL";

public static string GetDistinctRoleIdsForPreview => 
                 $@"SELECT DISTINCT RoleId
                         FROM [{AdminSchema}]. TileLayout
                         WHERE DashboardProfileId = @DashboardProfileId
                         AND UserId IS NULL";

        #endregion

        #endregion

        #region Update

public static string UpdateTileDisplayOrder => 
                 $@"UPDATE [{AdminSchema}]. TileLayout 
                       SET DisplayOrder = @DisplayOrder 
                       WHERE Id = @Id";

public static string UpdateBaseTileLayout => 
                 $@"UPDATE [{AdminSchema}]. TileLayout
                        SET 
                        Row = @Row,
                        Col = @Col,
                        RowSpan = @RowSpan,
                        ColSpan = @ColSpan,
                        DisplayOrder = @DisplayOrder
                        WHERE Id = @Id";

public static string UpdateRoleTileLayout => 
                 $@"UPDATE [{AdminSchema}].TileLayout
                           SET
                           Row = @Row,
                           Col = @Col,
                           RowSpan = @RowSpan,
                           ColSpan = @ColSpan,
                           DisplayOrder = @DisplayOrder
                          WHERE DashboardProfileId = @DashboardProfileId
                          AND ((RoleId = @RoleId) OR (@RoleId IS NULL AND RoleId IS NULL))
                          AND UserId IS NULL
                          AND ISNULL(ChartConfigurationId, 0) = ISNULL(@ChartConfigurationId, 0)
                          AND ISNULL(NotificationId, 0) = ISNULL(@NotificationId, 0)
                          AND ISNULL(KpiId, 0) = ISNULL(@KpiId, 0)
                          AND ISNULL(LinkId, 0) = ISNULL(@LinkId, 0)
                          AND CAST(ISNULL(IsNotificationGrid, 0) AS INT) = CAST(ISNULL(@IsNotificationGrid, 0) AS INT)
                          AND CAST(ISNULL(IsKpiGrid, 0) AS INT) = CAST(ISNULL(@IsKpiGrid, 0) AS INT)";

public static string UpdateUserTileLayout => 
                 $@"UPDATE [{AdminSchema}].TileLayout
                             SET 
                             Row = @Row,
                             Col = @Col,
                             RowSpan = @RowSpan,
                             ColSpan = @ColSpan,
                             DisplayOrder = @DisplayOrder
                             WHERE Id = @Id
                               AND UserId = @UserId";

        #endregion

        #region Insert

       
public static string InsertUserTile => 
                 $@"INSERT INTO [{AdminSchema}].TileLayout
                         (
                             DashboardProfileId,
                             ChartConfigurationId,
                             NotificationId,
                             KpiId,
                             Row,
                             Col,
                             RowSpan,
                             ColSpan,
                             DisplayOrder,
                             UserId,
                             RoleId,
                             LinkId,
                             OriginalTileId,
                             IsNotificationGrid,
                             IsKpiGrid
                         )
                         VALUES
                         (
                             @DashboardProfileId,
                             @ChartConfigurationId,
                             @NotificationId,
                             @KpiId,
                             @Row,
                             @Col,
                             @RowSpan,
                             @ColSpan,
                             @DisplayOrder,
                             @UserId,
                             @RoleId,
                             @LinkId,
                             @OriginalTileId,
                             @IsNotificationGrid,
                             @IsKpiGrid
                         );
                         
                         SELECT CAST(SCOPE_IDENTITY() AS INT);";

public static string BulkInsertUserTiles => 
                 $@"INSERT INTO [{AdminSchema}].TileLayout
                         (
                             DashboardProfileId,
                             ChartConfigurationId,
                             NotificationId,
                             KpiId,
                             Row,
                             Col,
                             RowSpan,
                             ColSpan,
                             DisplayOrder,
                             UserId,
                             RoleId,
                             LinkId,
                             OriginalTileId,
                             IsNotificationGrid,
                             IsKpiGrid
                         )
                         VALUES
                         (
                             @DashboardProfileId,
                             @ChartConfigurationId,
                             @NotificationId,
                             @KpiId,
                             @Row,
                             @Col,
                             @RowSpan,
                             @ColSpan,
                             @DisplayOrder,
                             @UserId,
                             @RoleId,
                             @LinkId,
                             @OriginalTileId,
                             @IsNotificationGrid,
                             @IsKpiGrid
                         )";

        #endregion
    }
}