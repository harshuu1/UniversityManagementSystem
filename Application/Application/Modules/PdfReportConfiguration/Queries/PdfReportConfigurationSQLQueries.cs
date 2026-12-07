using Entities.Enums;

namespace Application.Modules.PdfReportConfiguration.Queries
{
    public static class PdfReportConfigurationSQLQuery
    {
        private static string AdminSchema = DatabaseSchema.Admin.ToString();
        private static string ConfigSchema = DatabaseSchema.Config.ToString();

        #region GET
        public static string GetAll => $@" SELECT *  FROM [{AdminSchema}].PdfReportConfiguration";

        #endregion
        #region GET BY ID

        public static string GetById => $@"
            SELECT 
                ID,
                Name,
                UploadReport AS UploadReportPath,
                ContinuationReportFilePath,
                MaxDetailRecordsFirstPage,
                ContinuationPageDetailCount,
                CreatedBy,
                CreatedDate,
                ModifiedBy,
                ModifiedDate
            FROM [{AdminSchema}].PdfReportConfiguration
            WHERE ID = @id";

        #endregion

        #region GRID LIST

        public static string BaseQuery => $@"
            SELECT 
                prc.ID,
                prc.Name,
                prc.UploadReport AS UploadReportPath,
                prc.CreatedBy,
                prc.CreatedDate,
                prc.ModifiedBy,
                prc.ModifiedDate
            FROM [{AdminSchema}].PdfReportConfiguration prc";

        public static string CountQuery => $@"
            SELECT COUNT(*)
            FROM [{AdminSchema}].PdfReportConfiguration prc";

        #endregion

        #region INSERT

        public static string InsertConfiguration => $@"
            INSERT INTO [{AdminSchema}].PdfReportConfiguration
            (
                Name,
                UploadReport,
                ContinuationReportFilePath,
                MaxDetailRecordsFirstPage,
                ContinuationPageDetailCount,
                CreatedBy,
                CreatedDate
            )
            VALUES
            (
                @Name,
                @UploadReportPath,
                @ContinuationReportFilePath,
                @MaxDetailRecordsFirstPage,
                @ContinuationPageDetailCount,
                @CreatedBy,
                @CreatedDate
            );
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        #endregion

        #region UPDATE

        public static string UpdateWithUpload => $@"
            UPDATE [{AdminSchema}].PdfReportConfiguration
            SET 
                Name = @Name,
                UploadReport = @UploadReportPath,
                ContinuationReportFilePath = @ContinuationReportFilePath,
                MaxDetailRecordsFirstPage = @MaxDetailRecordsFirstPage,
                ContinuationPageDetailCount = @ContinuationPageDetailCount,
                ModifiedBy = @ModifiedBy,
                ModifiedDate = @ModifiedDate
            WHERE ID = @Id";

        public static string UpdateWithoutUpload => $@"
            UPDATE [{AdminSchema}].PdfReportConfiguration
            SET 
                Name = @Name,
                ContinuationReportFilePath = @ContinuationReportFilePath,
                MaxDetailRecordsFirstPage = @MaxDetailRecordsFirstPage,
                ContinuationPageDetailCount = @ContinuationPageDetailCount,
                ModifiedBy = @ModifiedBy,
                ModifiedDate = @ModifiedDate
            WHERE ID = @Id";

        #endregion

        #region DELETE CONFIGURATION

        public static string DeleteConfiguration => $@"
            DELETE FROM [{AdminSchema}].PdfReportConfiguration
            WHERE ID = @id";

        #endregion

        #region EXISTS CHECK

        public static string ExistsByName => $@"
            SELECT COUNT(1)
            FROM [{AdminSchema}].PdfReportConfiguration
            WHERE Name = @Name";

        public static string DuplicateCheck_Update => $@"
            SELECT COUNT(1)
            FROM [{AdminSchema}].PdfReportConfiguration
            WHERE Name = @Name AND ID <> @Id";

        #endregion

        #region CONTROL MAPPING CONFIG ROWS

        public static string InsertMapping => $@"
            INSERT INTO [{AdminSchema}].PdfReportControlMapping
            (ReportId, EntityId, DetailEntityId, QueryId, DetailQueryId, CreatedDate)
            VALUES (@ReportId, @EntityId, @DetailEntityId, @QueryId, @DetailQueryId, GETDATE())";

        public static string DeleteMappingByReportId => $@"
            DELETE FROM [{AdminSchema}].PdfReportControlMapping
            WHERE ReportId = @ReportId AND PdfFieldName IS NULL";

        public static string GetMappingByReportId => $@"
            SELECT 
                pcm.ID,
                pcm.ReportId,
                pcm.EntityId,
                pcm.DetailEntityId,
                pcm.QueryId,
                pcm.DetailQueryId,
                t.Name   AS EntityName,
                dt.Name  AS DetailEntityName,
                q.Name   AS QueryName,
                dq.Name  AS DetailQueryName
            FROM [{AdminSchema}].PdfReportControlMapping pcm
            LEFT JOIN [{ConfigSchema}].TableDefination t   ON pcm.EntityId       = t.ID
            LEFT JOIN [{ConfigSchema}].TableDefination dt  ON pcm.DetailEntityId = dt.ID
            LEFT JOIN [{AdminSchema}].PredefinedQueries q  ON pcm.QueryId        = q.ID
            LEFT JOIN [{AdminSchema}].PredefinedQueries dq ON pcm.DetailQueryId  = dq.ID
            WHERE pcm.ReportId = @ReportId
              AND pcm.PdfFieldName IS NULL";

        public static string DeleteMapping => $@"
            DELETE FROM [{AdminSchema}].PdfReportControlMapping
            WHERE ID = @Id AND PdfFieldName IS NULL";

        #endregion

        #region FIELD MAPPING

        public static string InsertFieldMapping => $@"
            INSERT INTO [{AdminSchema}].PdfReportControlMapping
            (
                ReportId,
                EntityId,
                DetailEntityId,
                QueryId,
                DetailQueryId,
                PdfFieldName,
                EntityFieldId,
                QueryFieldName ,
                CreatedDate
            )
            VALUES
            (
                @ReportId,
                @EntityId,
                @DetailEntityId,
                @QueryId,
                @DetailQueryId,
                @PdfFieldName,
                @EntityFieldId,
                @QueryFieldName ,
                GETDATE()
            );
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        public static string GetFieldMappingByTab => $@"
        SELECT
            pcm.ID,
            pcm.ReportId,
            pcm.EntityId,
            pcm.DetailEntityId,
            pcm.QueryId,
            pcm.DetailQueryId,
            pcm.PdfFieldName,
            pcm.EntityFieldId,
            pcm.QueryFieldName,     -- ⭐ ADD THIS
            f.Name AS TableFieldName
        FROM [Admin].PdfReportControlMapping pcm
        LEFT JOIN [Config].FieldDefination f 
            ON pcm.EntityFieldId = f.ID
        WHERE pcm.ReportId = @ReportId
        AND pcm.PdfFieldName IS NOT NULL
        AND (
                (@TabIndex = 0 AND pcm.DetailEntityId IS NULL AND pcm.DetailQueryId IS NULL)
             OR (@TabIndex > 0 AND @DetailEntityId IS NOT NULL AND pcm.DetailEntityId = @DetailEntityId)
             OR (@TabIndex > 0 AND @DetailQueryId IS NOT NULL AND pcm.DetailQueryId = @DetailQueryId)

        )";

        // FIX: Same wrong table fix as above
        public static string GetAllFieldMappings => $@"
           SELECT
            pcm.ID,
            pcm.ReportId,
            pcm.EntityId,
            pcm.DetailEntityId,
            pcm.PdfFieldName,
            pcm.EntityFieldId,
            pcm.QueryFieldName,   -- ⭐ ADD THIS
            f.Name AS TableFieldName
        FROM [Admin].PdfReportControlMapping pcm
        LEFT JOIN [Config].FieldDefination f 
            ON pcm.EntityFieldId = f.ID
        WHERE pcm.ReportId = @ReportId
        AND pcm.PdfFieldName IS NOT NULL";

        public static string DeleteFieldMapping => $@"
            DELETE FROM [{AdminSchema}].PdfReportControlMapping
            WHERE ID = @Id AND PdfFieldName IS NOT NULL";

        //public static string GetPdfFilePath => $@"
        //    SELECT UploadReport
        //    FROM [{AdminSchema}].PdfReportConfiguration
        //    WHERE ID = @ReportId";
        public static string GetPdfFilePaths => $@"
            SELECT UploadReport, ContinuationReportFilePath 
            FROM [{AdminSchema}].PdfReportConfiguration 
            WHERE ID = @ReportId";

        public static string CheckDuplicateFieldMapping => $@"
        SELECT COUNT(1)
        FROM [{AdminSchema}].PdfReportControlMapping
        WHERE ReportId = @ReportId
        AND PdfFieldName = @PdfFieldName
        AND PdfFieldName IS NOT NULL";

        public static string CheckDuplicateEntityFieldMapping => $@"
        SELECT COUNT(1)
        FROM [{AdminSchema}].PdfReportControlMapping
        WHERE ReportId = @ReportId
        AND EntityFieldId = @EntityFieldId
        AND EntityFieldId IS NOT NULL
        AND PdfFieldName IS NOT NULL
        AND (@DetailEntityId IS NULL AND DetailEntityId IS NULL 
             OR DetailEntityId = @DetailEntityId)";

        public static string CheckDuplicateQueryFieldMapping => $@"
        SELECT COUNT(1)
        FROM [{AdminSchema}].PdfReportControlMapping
        WHERE ReportId = @ReportId
        AND QueryFieldName = @QueryFieldName
        AND QueryFieldName IS NOT NULL
        AND PdfFieldName IS NOT NULL
        AND (@DetailQueryId IS NULL AND DetailQueryId IS NULL 
             OR DetailQueryId = @DetailQueryId)";

        public static string DeleteFieldMappingsByReportId => $@"
            DELETE FROM [{AdminSchema}].PdfReportControlMapping 
            WHERE ReportId = @ReportId AND PdfFieldName IS NOT NULL";

        public static string DeleteControlMappingByReportId => $@"
        DELETE FROM [{AdminSchema}].PdfReportControlMapping 
        WHERE ReportId = @ReportId AND PdfFieldName IS NULL";

        #endregion

        #region FIELD MAPPING FILTERATION

        public static string FieldMappingBaseQuery =>
    $@"SELECT
        m.ID                AS id,
        m.PdfFieldName      AS pdfFieldName,
        f.Name              AS tableFieldName,
        m.QueryFieldName    AS queryFieldName
      FROM [{AdminSchema}].PdfReportControlMapping m
      LEFT JOIN [{ConfigSchema}].FieldDefination f
        ON m.EntityFieldId = f.ID
      WHERE m.ReportId = @ReportId
        AND m.PdfFieldName IS NOT NULL
        AND (
              (@TabIndex = 0 AND m.DetailEntityId IS NULL AND m.DetailQueryId IS NULL)
           OR (@TabIndex > 0 AND m.DetailEntityId = @DetailEntityId)
           OR (@TabIndex > 0 AND m.DetailQueryId  = @DetailQueryId)
            )
    ";

        public static string FieldMappingCountQuery =>
            $@"SELECT COUNT(*)
      FROM [{AdminSchema}].PdfReportControlMapping m
      LEFT JOIN [{ConfigSchema}].FieldDefination f
        ON m.EntityFieldId = f.ID
      WHERE m.ReportId = @ReportId
        AND m.PdfFieldName IS NOT NULL
        AND (
              (@TabIndex = 0 AND m.DetailEntityId IS NULL AND m.DetailQueryId IS NULL)
           OR (@TabIndex > 0 AND m.DetailEntityId = @DetailEntityId)
           OR (@TabIndex > 0 AND m.DetailQueryId  = @DetailQueryId)
            )
    ";

        #endregion

        #region TABLE / ENTITY FIELDS

        // FIX: Was querying non-existent [AdminSchema].TableFields
        //      Now correctly uses [ConfigSchema].FieldDefination
        public static string GetTableFields => $@"
            SELECT 
                f.ID          AS FieldId,
                f.Name        AS FieldName,
                f.Name        AS TableFieldName,
                f.DisplayName
            FROM [{ConfigSchema}].FieldDefination f
            WHERE f.TableId = @tableId
            ORDER BY f.Name";

        #endregion

        #region ENTITY (TABLE) DROPDOWNS

        public static string GetEntities => $@"
            SELECT ID, Name
            FROM [{ConfigSchema}].TableDefination
            WHERE ParentId IS NULL
            ORDER BY Name";

        public static string GetDetailEntitiesByParentId => $@"
            SELECT t.ID, t.Name, t.ParentId
            FROM [{ConfigSchema}].TableDefination t
            WHERE t.ParentId = @EntityId
            ORDER BY t.Name";

        #endregion

        #region PREDEFINED QUERY DROPDOWNS

        public static string GetPredefinedQueries => $@"
            SELECT pq.ID, pq.Name, pq.ParentId
            FROM [{AdminSchema}].PredefinedQueries pq
            INNER JOIN [{AdminSchema}].QueryType qt ON pq.QueryTypeId = qt.ID
            WHERE qt.Name = 'Reports'
              AND pq.ParentId IS NULL
            ORDER BY pq.Name";

        public static string GetDetailQueriesByParentId => $@"
            SELECT child.ID, child.Name, child.ParentId
            FROM [{AdminSchema}].PredefinedQueries child
            WHERE child.ParentId = @QueryId
            ORDER BY child.Name";

        #endregion
    }
}