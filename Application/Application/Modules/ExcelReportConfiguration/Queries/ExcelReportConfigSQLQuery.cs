using Entities.Enums;

namespace Application.Modules.ExcelReportConfig.Queries
{
    public class ExcelReportConfigSQLQuery
    {
        private static string AdminSchema = DatabaseSchema.Admin.ToString();

        #region GET

        public static string GetAllQuery =
        $@"SELECT 
                e.Id,
                e.ReportName,
                e.Description,
                e.HeaderQueryId,
                p.Name AS HeaderQueryName,
                e.CreatedDate
           FROM [{AdminSchema}].[ExcelReportConfig] e
           LEFT JOIN [{AdminSchema}].[PredefinedQueries] p ON p.Id = e.HeaderQueryId";

        public static string GetById =
        $@"SELECT 
                e.Id,
                e.ReportName,
                e.Description,
                e.HeaderQueryId,
                p.Name AS HeaderQueryName,
                e.CreatedDate
           FROM [{AdminSchema}].[ExcelReportConfig] e
           LEFT JOIN [{AdminSchema}].[PredefinedQueries] p ON p.Id = e.HeaderQueryId
           WHERE e.Id = @Id";

        public static string GetHeaderFieldsByConfigId =
        $@"SELECT FieldName
           FROM [{AdminSchema}].[ExcelReportHeaderFields]
           WHERE ExcelConfigId = @Id";

        #endregion

        #region QUERY DROPDOWN

        public static string GetHeaderQueries =
        $@"SELECT Id, Name
           FROM [{AdminSchema}].[PredefinedQueries]
           ORDER BY Name";

        public static string GetQueryFields =
        $@"SELECT ParamName
           FROM [{AdminSchema}].[PredefinedQueryParameters]
           WHERE QueryId = @QueryId";

        #endregion

        #region INSERT

        public static string InsertMasterQuery =
    $@"INSERT INTO [{AdminSchema}].[ExcelReportConfig]
         (ReportName, Description, HeaderQueryId, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
     OUTPUT INSERTED.Id
     VALUES (@ReportName, @Description, @HeaderQueryId, @CreatedBy, GETUTCDATE(), @ModifiedBy, GETUTCDATE());";


        public static string InsertHeaderField =
        $@"INSERT INTO [{AdminSchema}].[ExcelReportHeaderFields]
               (ExcelConfigId, FieldName)
           VALUES (@ExcelConfigId, @FieldName);";

        #endregion

        #region UPDATE

        public static string UpdateMasterQuery =
        $@"UPDATE [{AdminSchema}].[ExcelReportConfig]
           SET ReportName    = @ReportName,
               Description   = @Description,
               HeaderQueryId = @HeaderQueryId
           WHERE Id = @Id;";

        public static string DeleteHeaderFieldsByConfigId =
        $@"DELETE FROM [{AdminSchema}].[ExcelReportHeaderFields]
           WHERE ExcelConfigId = @Id;";

        public static string DuplicateReportNameCheck =>
                $@"SELECT COUNT(1)
           FROM [{AdminSchema}].ExcelReportConfig
           WHERE ReportName = @ReportName
           AND (@Id = 0 OR Id != @Id);";

        #endregion

        #region DELETE

        public static string DeleteMasterQuery =
        $@"DELETE FROM [{AdminSchema}].[ExcelReportConfig]
           WHERE Id = @Id;";

        #endregion
    }
}