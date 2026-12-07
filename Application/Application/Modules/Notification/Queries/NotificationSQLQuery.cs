using Entities.Enums;

namespace Application.Modules.Notification.Queries
{
    public static class NotificationSQLQuery
    {

        private static string AdminSchema = DatabaseSchema.Admin.ToString();
        private static string AdminConfig = DatabaseSchema.Config.ToString();

        #region SELECT / GET

        public static string GetNotificationById =
            $@"SELECT 
                N.Id,
                N.Notification,
                N.NotificationTitle,
                N.PredefinedQueryId,
                P.Name AS QueryName,
                N.StartDate,
                N.RecurrenceRule,
                N.CreatedBy,
                N.ModifiedBy,
                N.CreatedDate,
                N.ModifiedDate,
                N.FormId,
                N.ReportId
              FROM
                [{AdminSchema}].Notification N
              LEFT JOIN 
                [{AdminSchema}].PredefinedQueries P 
                   ON P.Id = N.PredefinedQueryId
              WHERE 
              N.Id = @Id;
            ";


        public static string GetTotalCount =
            $@"SELECT 
               COUNT(*)
               FROM 
               [{AdminSchema}].Notification N
               LEFT JOIN 
               [{AdminSchema}].PredefinedQueries P 
               ON P.Id = N.PredefinedQueryId
               {{0}};
            ";


        //public static string GetAllNotifications => @"SELECT * FROM Notification";

        public static string GetNotificationsForDashboard =>
            $@"SELECT DISTINCT
                N.*
                FROM
                [{AdminSchema}].Notification AS N
                INNER JOIN
                [{AdminSchema}].TileLayout AS TL
                ON TL.NotificationId = N.Id
                WHERE
                TL.DashboardProfileId = @DashboardProfileId
                AND TL.NotificationId IS NOT NULL
            ";

        #region Filteration Query
        public static string CountQuery =>
            $@"SELECT
               COUNT(*)
               FROM
               [{AdminSchema}].Notification N
               LEFT JOIN [{AdminSchema}].PredefinedQueries P
               ON P.Id = N.PredefinedQueryId
               LEFT JOIN [{AdminConfig}].ClientForm CF
               ON CF.ID = TRY_CAST(N.FormId AS INT)
               LEFT JOIN [{AdminConfig}].TableDefination TD
               ON TD.ID = CF.TableId
               LEFT JOIN [{AdminSchema}].Report R
               ON R.ID = TRY_CAST(N.ReportId AS INT)
            ";
        public static string BaseQuery =>
            $@"SELECT 
                N.Id,
                N.Notification,
                N.NotificationTitle,
                N.PredefinedQueryId,
                P.Name AS QueryName,
                N.StartDate,
                N.RecurrenceRule,
                N.CreatedBy,
                N.ModifiedBy,
                N.CreatedDate,
                N.ModifiedDate,
                N.FormId,
                CF.Name AS ClientFormName,       
                TD.Name AS TableDefinitionName,  
                COALESCE(CF.Name, TD.Name) AS FormName, 
                N.ReportId,
                R.Name AS ReportName,    
                R.FileName AS FileName 
                FROM [{AdminSchema}].Notification N
                LEFT JOIN [{AdminSchema}].PredefinedQueries P 
                    ON P.Id = N.PredefinedQueryId
                LEFT JOIN [{AdminConfig}].ClientForm CF   
                    ON CF.ID = TRY_CAST(N.FormId AS INT)      
                LEFT JOIN [{AdminConfig}].TableDefination TD
                    ON TD.ID = CF.TableId                      
                LEFT JOIN [{AdminSchema}].Report R
                    ON R.ID = TRY_CAST(N.ReportId AS INT) 
            ";
        #endregion Filteration Query
        public static string GetAllActiveNotifications =>
                    $@"SELECT
                    *
                 FROM
                    [{AdminSchema}].Notification
                 WHERE
                    IsActive = 1;
";
        public static string GetNotificationUsage =>
                    $@"SELECT
                   DN.Id,
                   DP.Name AS DashboardProfileName,
                   DN.NotificationId
               FROM
                   [{AdminSchema}].DashboardNotificationGrid AS DN
               INNER JOIN
                   [{AdminSchema}].DashboardProfile AS DP
                   ON DN.DashboardProfileId = DP.Id
               WHERE
                   DN.NotificationId = @NotificationId;
";

public static string CheckNotificationExists => 
            $@"SELECT
                   COUNT(1)
               FROM
                   [{AdminSchema}].Notification
               WHERE
                   NotificationTitle = @NotificationTitle
                   AND Id != @Id
";
        #endregion

        #region PUT & POST
        public static string CreateNotification =>
           $@" INSERT INTO
                 [{AdminSchema}].Notification
                 (
                     Notification,
                     NotificationTitle,
                     PredefinedQueryId,
                     StartDate,
                     RecurrenceRule,
                     CreatedBy,
                     CreatedDate,
                     FormId,
                     ReportId
                 )
             VALUES
                 (
                     @Notification,
                     @NotificationTitle,
                     @PredefinedQueryId,
                     @StartDate,
                     @RecurrenceRule,
                     @CreatedBy,
                     @CreatedDate,
                     @FormId, 
                     @ReportId
                 );
             
             SELECT
                 CAST(SCOPE_IDENTITY() AS INT)
";

        public static string UpdateNotification =>
                   $@"UPDATE
                   [{AdminSchema}].Notification
                   SET
                   Notification      = @Notification,
                   NotificationTitle = @NotificationTitle,
                   PredefinedQueryId = @PredefinedQueryId,
                   StartDate         = @StartDate,
                   RecurrenceRule    = @RecurrenceRule,
                   ModifiedBy        = @ModifiedBy,
                   ModifiedDate      = @ModifiedDate,
                   FormId = @FormId,
                   ReportId = @ReportId
                   WHERE
                   Id = @ID;
";
        #endregion

        #region DELETE
        public static string DeleteNotification =>
                   $@"DELETE
               FROM
                   [{AdminSchema}].Notification
               WHERE
                   Id = @Id;
";


        #endregion

    }
}
