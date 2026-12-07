using Entities.Enums;

namespace Application.Modules.PredefinedQuery.Queries
{
    public static class PredefinedQuerySQLQuery
    {
        private static string AdminSchema = DatabaseSchema.Admin.ToString();

        #region GET

        public static string GetReportingQueriesBase => $@"
SELECT pq.ID, pq.Name, pq.QueryTypeId, pq.QueryRole
FROM [{AdminSchema}].PredefinedQueries pq
WHERE pq.ID <> @CurrentQueryId
  AND pq.QueryRole = @DetailRole
ORDER BY pq.Name;
";
        public static string HasChildrenQuery => $@"
SELECT COUNT(1)
FROM [{AdminSchema}].PredefinedQueryDetails
WHERE HeaderQueryId = @ParentId;
";

        public static string GetAll => $@"
            SELECT 
                PQ.ID AS Id,
                PQ.Name AS Name,
                PQ.UsageDescription,
                PQ.QueryDescription,
                PQ.DynamicQuery,
                PQ.QueryTypeId,
                PQ.ParentId,
                PQ.QueryRole,
                QT.Name AS QueryTypeName,
                PQ.PageOffSet,
                PQ.PageSize,
                PQ.StartDate,
                PQ.EndDate,
                PQ.CREATEDBY AS CreatedBy,
                PQ.CREATEDDATE AS CreatedDate,
                PQ.MODIFIEDBY AS ModifiedBy,
                PQ.MODIFIEDDATE AS ModifiedDate
               FROM [{AdminSchema}].PredefinedQueries PQ
               INNER JOIN [{AdminSchema}].QueryType QT
                ON PQ.QueryTypeId = QT.Id";



public static string GetById = 
         $@"SELECT
                [Id],
                [Name],
                [UsageDescription],
                [QueryDescription],
                [DynamicQuery],
                [QueryTypeId],
                [PageOffSet],
                [PageSize],
                [ParentId],
                [QueryRole],
                [CREATEDBY] AS CreatedBy,
                [CREATEDDATE] AS CreatedDate,
                [MODIFIEDDATE] AS ModifiedDate,
                [MODIFIEDBY] AS ModifiedBy
              FROM [{AdminSchema}].PredefinedQueries
              WHERE [Id] = @Id";

        public static string GetDetailIdsByHeaderId => $@"
SELECT DetailQueryId
FROM [{AdminSchema}].PredefinedQueryDetails
WHERE HeaderQueryId = @HeaderQueryId
ORDER BY SortOrder, DetailQueryId;
";


        public static string GetHeaderIdsByDetailId => $@"
SELECT HeaderQueryId
FROM [{AdminSchema}].PredefinedQueryDetails
WHERE DetailQueryId = @DetailQueryId
ORDER BY HeaderQueryId;
";

        public static string GetForDropdown => $@"
            SELECT 
                [Id] AS ID,
                [Name]
               FROM [{AdminSchema}].PredefinedQueries
               ORDER BY [Name]";

        public static string GetFieldTypes =>
          $@"SELECT
                Id,
                Name
               FROM [{AdminSchema}].FieldTypes";

        public static string CountPredefinedQueries =>
          $@"SELECT
             COUNT(*)
             FROM [{AdminSchema}].PredefinedQueries
             {0}";

public static  string GetPagedPredefinedQueries = 
          $@"SELECT * 
               FROM [{AdminSchema}].PredefinedQueries
            {{0}}
            ORDER BY {{1}}
            OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY;";

        public static string GetDynamicQueryByName =>
          $@"SELECT
             DynamicQuery
             FROM [{AdminSchema}].PredefinedQueries
             WHERE Name = @Name";

        public static string CheckQueryTypeExists =>
         $@"SELECT
           COUNT(1)
             FROM [{AdminSchema}].QueryType
             WHERE Id = @Id";

       
public static string GetKpisForQuery => 
         $@"SELECT
              Id,
              PredefinedQueryId,
              CreatedBy,
              KPITitle
            FROM [{AdminSchema}].Kpi
            WHERE PredefinedQueryId = @Id";

       
public static string GetPdfReportUsage => 
         $@"SELECT
                 P.Name AS Name,
                 'PdfReport (Header)' AS Type
            FROM [{AdminSchema}].PdfReportConfiguration P
            WHERE P.HeaderQuery = @PredefinedQueryId

            UNION ALL

             SELECT
                 P.Name AS Name,
                 'PdfReport (Detail)' AS Type
            FROM [{AdminSchema}].PdfReportConfiguration P
            WHERE P.DetailQuery = @PredefinedQueryId";

public static string GetNotificationUsage => 
         $@"SELECT
                 N.NotificationTitle AS Name,
                 'Notification' AS Type
            FROM [{AdminSchema}].Notification N
            WHERE N.PredefinedQueryId = @PredefinedQueryId";


public static string GetKpiUsage => 
         $@"SELECT
                K.KPITitle AS Name,
                'KPI' AS Type
            FROM [{AdminSchema}].Kpi K
            WHERE K.PredefinedQueryId = @PredefinedQueryId";

        

public static string GetChartsUsage => 
         $@"SELECT
               c.DisplayName AS Name,
               'chart' AS Type
            FROM [{AdminSchema}].ChartConfiguration c
            WHERE c.QueryId = @PredefinedQueryId";

        
public static string PredefinedParameters => 
         $@"SELECT
              p.ParamName AS Name,
              'PredefinedParameters' AS Type
            FROM [{AdminSchema}].PredefinedQueryParameters p
            WHERE p.PredefinedQueriesID = @PredefinedQueryId";

        public static string GetEmailTemplateUsage => $@"
    SELECT ET.Name AS Name, 'Email Template (Header)' AS Type
    FROM [{AdminSchema}].EmailTemplate ET
    WHERE ET.HeaderQueryId = @PredefinedQueryId

    UNION ALL

    SELECT ET.Name AS Name, 'Email Template (Detail)' AS Type
    FROM [{AdminSchema}].EmailTemplateDetailTables ETDT
    INNER JOIN [{AdminSchema}].EmailTemplate ET
        ON ET.Id = ETDT.EmailTemplateId
    WHERE ETDT.DetailQueryId = @PredefinedQueryId";


        public static string CheckIsUsedAsHeader => $@"
SELECT child.Name AS Name, 'Detail Query' AS Type
FROM [{AdminSchema}].PredefinedQueryDetails pqd
INNER JOIN [{AdminSchema}].PredefinedQueries child
    ON pqd.DetailQueryId = child.ID
WHERE pqd.HeaderQueryId = @PredefinedQueryId;
";


        public static string CheckIsUsedAsDetail => $@"
SELECT parent.Name AS Name, 'Header Query' AS Type
FROM [{AdminSchema}].PredefinedQueryDetails pqd
INNER JOIN [{AdminSchema}].PredefinedQueries parent
    ON pqd.HeaderQueryId = parent.ID
WHERE pqd.DetailQueryId = @PredefinedQueryId;
";

        public static string GetFileIntegrationUsage => $@"
    SELECT FIH.Name AS Name, 'File Integration' AS Type
    FROM [{AdminSchema}].FileIntegrationHeader FIH
    WHERE FIH.QueryId = @PredefinedQueryId";

        public static string GetRestPushIntegrationUsage => $@"
    SELECT RPIH.Name AS Name, 'REST Push Integration' AS Type, 'Header' AS Type
    FROM [{AdminSchema}].RestPushIntegrationHeader RPIH
    WHERE RPIH.QueryID = @PredefinedQueryId

    UNION ALL

    SELECT RPIH.Name AS Name, 'REST Push Integration' AS Type, 'Detail' AS Type
    FROM [{AdminSchema}].RestPushIntegrationHeader RPIH
    INNER JOIN [{AdminSchema}].RestPushIntegrationDetail RPID
        ON RPID.HeaderId = RPIH.Id         
    WHERE RPID.DetailQueryId = @PredefinedQueryId";

        public static string CheckPredefinedQueryExists => $@"
SELECT COUNT(1) 
FROM [{AdminSchema}].PredefinedQueries 
WHERE Name = @Name AND Id != @Id";


        public static string GetQueryNameById => $@"
SELECT Name 
FROM [{AdminSchema}].PredefinedQueries 
WHERE ID = @Id;
";

 
        public static string GetDetailQueryExternalUsages => $@"
-- PDF Reports referencing this Detail
SELECT P.Name AS Name, 'PDF Report' AS Type
FROM [{AdminSchema}].PdfReportConfiguration P
WHERE P.DetailQuery = @DetailQueryId

UNION ALL

-- Notifications
SELECT N.NotificationTitle AS Name, 'Notification' AS Type
FROM [{AdminSchema}].Notification N
WHERE N.PredefinedQueryId = @DetailQueryId

UNION ALL

-- KPIs
SELECT K.KPITitle AS Name, 'KPI' AS Type
FROM [{AdminSchema}].Kpi K
WHERE K.PredefinedQueryId = @DetailQueryId

UNION ALL

-- Charts
SELECT c.DisplayName AS Name, 'Chart' AS Type
FROM [{AdminSchema}].ChartConfiguration c
WHERE c.QueryId = @DetailQueryId

UNION ALL

-- Email Templates (via junction table EmailTemplateDetailTables)
SELECT ET.Name AS Name, 'Email Template' AS Type
FROM [{AdminSchema}].EmailTemplateDetailTables ETDT
INNER JOIN [{AdminSchema}].EmailTemplate ET
    ON ET.Id = ETDT.EmailTemplateId
WHERE ETDT.DetailQueryId = @DetailQueryId

UNION ALL

-- Predefined Parameters
SELECT p.ParamName AS Name, 'Predefined Parameter' AS Type
FROM [{AdminSchema}].PredefinedQueryParameters p
WHERE p.PredefinedQueriesID = @DetailQueryId

UNION ALL

-- File Integrations
SELECT FIH.Name AS Name, 'File Integration' AS Type
FROM [{AdminSchema}].FileIntegrationHeader FIH
WHERE FIH.QueryId = @DetailQueryId

UNION ALL

-- REST Push Integrations (Header level)
SELECT RPIH.Name AS Name, 'REST Push Integration' AS Type
FROM [{AdminSchema}].RestPushIntegrationHeader RPIH
WHERE RPIH.QueryID = @DetailQueryId

UNION ALL

-- REST Push Integrations (Detail level)
SELECT RPIH.Name AS Name, 'REST Push Integration (Detail)' AS Type
FROM [{AdminSchema}].RestPushIntegrationHeader RPIH
INNER JOIN [{AdminSchema}].RestPushIntegrationDetail RPID
    ON RPID.HeaderId = RPIH.Id
WHERE RPID.DetailQueryId = @DetailQueryId;
";


        #endregion

        #region POST & PUT

        /// <summary>
        /// NEW: Inserts one Header–Detail link into junction table.
        /// Called in a loop with incrementing SortOrder.
        /// </summary>
        public static string InsertHeaderDetail => $@"
INSERT INTO [{AdminSchema}].PredefinedQueryDetails
    (HeaderQueryId, DetailQueryId, SortOrder, CreatedDate, CreatedBy)
VALUES
    (@HeaderQueryId, @DetailQueryId, @SortOrder, GETUTCDATE(), @CreatedBy);
";

        /// <summary>
        /// NEW: Removes all Detail links for a given Header from junction table.
        /// Used before re-assigning on Update, and during Delete.
        /// </summary>
        public static string ClearDetailsByHeaderId => $@"
DELETE FROM [{AdminSchema}].PredefinedQueryDetails
WHERE HeaderQueryId = @HeaderQueryId;
";

        /// <summary>CHANGE: Added QueryRole to INSERT. ParentId intentionally NOT inserted — junction table handles relationships.</summary>
        public static string Create => $@"
            INSERT INTO [{AdminSchema}].[PredefinedQueries] 
            ([Name], [UsageDescription], [QueryDescription], [DynamicQuery], 
             [QueryTypeId], [PageOffSet], [PageSize], [QueryRole], [CREATEDBY], [CREATEDDATE], [MODIFIEDDATE])
            VALUES
            (@Name, @UsageDescription, @QueryDescription, @DynamicQuery,
             @QueryTypeId, @PageOffSet, @PageSize, @QueryRole, @CreatedBy, @CreatedDate, NULL);
            SELECT CAST(SCOPE_IDENTITY() as int);";

        /// <summary>CHANGE: Added QueryRole to UPDATE. ParentId intentionally NOT updated — junction table handles relationships.</summary>
        public static string Update => $@"
            UPDATE [{AdminSchema}].PredefinedQueries
            SET
                [Name] = @Name,
                [UsageDescription] = @UsageDescription,
                [QueryDescription] = @QueryDescription,
                [DynamicQuery] = @DynamicQuery,
                [QueryTypeId] = @QueryTypeId,
                [PageOffSet] = @PageOffSet,
                [PageSize] = @PageSize,
                [QueryRole] = @QueryRole,
                [MODIFIEDBY] = @ModifiedBy,
                [MODIFIEDDATE] = @ModifiedDate
                WHERE [Id] = @Id";

        #endregion

        #region DELETE

        public static string Delete =>
           $@"DELETE FROM [{AdminSchema}].PredefinedQueries WHERE [Id] = @Id";

        public static string DeleteHeaderAndDetailLinks => $@"
        DELETE FROM [{AdminSchema}].PredefinedQueryDetails
        WHERE DetailQueryId = @Id OR HeaderQueryId = @Id;
        ";


        #endregion

        #region KPI UPDATE

        public static  string UpdateKpi = 
        $@"UPDATE [{AdminSchema}].Kpi
            SET 
            ActualValue = @ActualValue, ModifiedDate = GETUTCDATE()
            WHERE Id = @Id";

        
public static string InsertKpiMeasurement => 
        $@"INSERT INTO [{AdminSchema}].KpiMesurement
            (
                KpiId,
                ActualValue,
                MeasureDate,
                CreatedBy
            )
            VALUES
            (
                @KpiId,
                @ActualValue,
                GETUTCDATE(),
                @CreatedBy
            )";

        #endregion

        #region Filteration Query

        public static string CountQuery => $@"
SELECT COUNT(*) 
FROM [{AdminSchema}].PredefinedQueries PQ 
LEFT JOIN [{AdminSchema}].QueryType QT 
    ON PQ.QueryTypeId = QT.Id ";

        public static string BaseQuery => $@"
SELECT PQ.ID, PQ.Name, PQ.UsageDescription, PQ.QueryDescription, PQ.ParentId,
       PQ.DynamicQuery, PQ.QueryTypeId, QT.Name AS queryTypeName,
       PQ.PageOffSet, PQ.PageSize, PQ.CreatedBy, PQ.CreatedDate,
       PQ.ModifiedBy, PQ.ModifiedDate, PQ.QueryRole
FROM [{AdminSchema}].PredefinedQueries PQ
LEFT JOIN [{AdminSchema}].QueryType QT 
    ON PQ.QueryTypeId = QT.Id";


        /// <summary>
        /// UPDATED: Uses junction table (EXISTS subquery) instead of self-join on ParentId.
        /// </summary>
        public static string ParentSearchQuery => $@"
SELECT DISTINCT
    P.ID,
    P.Name,
    P.UsageDescription,
    P.QueryDescription,
    P.DynamicQuery,
    P.QueryTypeId,
    QT.Name AS QueryTypeName,
    P.ParentId,
    P.PageOffSet,
    P.PageSize,
    P.CreatedBy,
    P.CreatedDate,
    P.ModifiedBy,
    P.ModifiedDate,
    P.QueryRole
FROM [{AdminSchema}].PredefinedQueries P
LEFT JOIN [{AdminSchema}].QueryType QT
    ON P.QueryTypeId = QT.Id
WHERE (P.QueryRole IS NULL OR P.QueryRole != 2)   -- ← ADD THIS
  AND (
      P.Name             LIKE '%' + @SearchText + '%'
   OR P.DynamicQuery     LIKE '%' + @SearchText + '%'
   OR P.QueryDescription LIKE '%' + @SearchText + '%'
   OR QT.Name            LIKE '%' + @SearchText + '%'
   OR EXISTS (
          SELECT 1
          FROM [{AdminSchema}].PredefinedQueryDetails pqd
          INNER JOIN [{AdminSchema}].PredefinedQueries C
              ON pqd.DetailQueryId = C.ID
          WHERE pqd.HeaderQueryId = P.ID
            AND (
                C.Name             LIKE '%' + @SearchText + '%'
             OR C.DynamicQuery     LIKE '%' + @SearchText + '%'
             OR C.QueryDescription LIKE '%' + @SearchText + '%'
            )
      )
  );
";

        /// <summary>
        /// UPDATED: Uses junction table to check if any Detail child matches search text.
        /// </summary>
        public static string ChildSearchExistsQuery => $@"
SELECT TOP 1 1
FROM [{AdminSchema}].PredefinedQueryDetails pqd
INNER JOIN [{AdminSchema}].PredefinedQueries C
    ON pqd.DetailQueryId = C.ID
WHERE
    C.Name             LIKE '%' + @SearchText + '%'
 OR C.DynamicQuery     LIKE '%' + @SearchText + '%'
 OR C.QueryDescription LIKE '%' + @SearchText + '%';
";

        #region Children Paged Query

        /// <summary>
        /// UPDATED: Uses junction table to fetch children for a given Header (parentId).
        /// </summary>
        public static string GetChildrenPagedQuery => $@"
SELECT
    PQ.ID,
    PQ.Name,
    PQ.UsageDescription,
    PQ.QueryDescription,
    PQ.DynamicQuery,
    PQ.QueryTypeId,
    QT.Name AS QueryTypeName,    
    PQ.QueryRole,
    pqd.SortOrder
FROM [{AdminSchema}].PredefinedQueryDetails pqd
INNER JOIN [{AdminSchema}].PredefinedQueries PQ
    ON pqd.DetailQueryId = PQ.ID
INNER JOIN [{AdminSchema}].QueryType QT   
    ON PQ.QueryTypeId = QT.Id
WHERE pqd.HeaderQueryId = @ParentId
ORDER BY pqd.SortOrder, PQ.ID;

SELECT COUNT(1)
FROM [{AdminSchema}].PredefinedQueryDetails
WHERE HeaderQueryId = @ParentId;
";

        #endregion

        #endregion
    }
}
