using Entities.Enums;

namespace Application.Modules.Chart.Queries
{
    public class ChartSQLQuery
    {

        private static string AdminSchema = DatabaseSchema.Admin.ToString();

        #region GET

        
public static string GetAll => 
          $@" SELECT *
            FROM [{AdminSchema}].ChartType;";




public static string GetById => 
          $@"SELECT * 
              FROM [{AdminSchema}].ChartConfiguration 
              WHERE Id = @Id;

             SELECT QueryFieldName 
              FROM [{AdminSchema}].ChartFieldMapping 
              WHERE ChartConfigurationId = @Id;
        ";

        
public static string GetPredefinedQueryById => 
          $@"SELECT DynamicQuery
                FROM [{AdminSchema}].PredefinedQueries
                WHERE Id = @Id;";

 public static string GetUsage => 
          $@"SELECT
               DC.Id,
               DP.Name AS DashboardProfileName,
               DC.ChartConfigurationId
               FROM [{AdminSchema}].DashboardChartConfiguration DC
               INNER JOIN [{AdminSchema}].DashboardProfile DP
               ON DC.DashboardProfileId = DP.Id
               WHERE DC.ChartConfigurationId = @ChartConfigurationId;
";
public static string GetConfigurationById => 
          $@"SELECT 
                c.Id AS ConfigId,
                c.ChartId,
                c.QueryId,
                c.DisplayName,
                ch.Name AS Type,
                c.CategoryField,
                c.ValueField,
                c.FromField,
                c.ToField,
                c.LowField,
                c.OpenField,
                c.CloseField,
                c.HighField,
                c.SeriesField,
                c.XField,
                c.YField,
                c.SizeField,
                c.XAxisTitle,
                c.YAxisTitle,
                c.ShowLegend,
                CAST(NULL AS nvarchar(50)) AS LegendPosition,
                pq.DynamicQuery AS Query
            FROM [{AdminSchema}].ChartConfiguration c
            INNER JOIN [{AdminSchema}].ChartType ch 
                ON c.ChartId = ch.Id
            INNER JOIN [{AdminSchema}].PredefinedQueries pq 
                ON c.QueryId = pq.Id
            WHERE c.Id = @Id;
        ";

       
public static string GetMappingFieldsById => 
          $@"SELECT QueryFieldName
              FROM [{AdminSchema}].ChartFieldMapping
              WHERE ChartConfigurationId = @Id;";
       
public static string CheckChartConfigurationExists => 
          $@"SELECT COUNT(1)
              FROM [{AdminSchema}].ChartConfiguration
              WHERE DisplayName = @DisplayName
              AND Id != @Id;";
        #region Filteratiom Query
public static string BaseQuery => 
          $@" SELECT 
                f.Id,
                f.ChartId,
                f.QueryId,
                f.DisplayName,
                a.Name AS ChartName,
                pq.Name AS QueryName
            FROM [{AdminSchema}].ChartConfiguration f
            LEFT JOIN [{AdminSchema}].ChartType a 
                ON f.ChartId = a.Id
            LEFT JOIN [{AdminSchema}].PredefinedQueries pq 
                ON f.QueryId = pq.Id
        ";
public static string CountQuery => 
          $@"SELECT COUNT(*)
               FROM [{AdminSchema}].ChartConfiguration f
               LEFT JOIN [{AdminSchema}].ChartType a 
                ON f.ChartId = a.Id
               LEFT JOIN [{AdminSchema}].PredefinedQueries pq 
                ON f.QueryId = pq.Id
        ";
        #endregion Filteration Query

        #endregion

        #region POST & PUT

public static string Create => 
         $@"INSERT INTO [{AdminSchema}].ChartConfiguration
           (
               Description,
               DisplayName,
               ChartId,
               QueryId,
               XField,
               YField,
               SeriesField,
               SizeField,
               LowField,
               HighField,
               OpenField,
               CloseField,
               VolumeField,
               CategoryField,
               ValueField,
               FromField,
               ToField,
               ChartOptionsJson,
               XAxisTitle,
               YAxisTitle,
               ShowLegend,
               IsStacked,
               CreatedBy,
               CreatedDate
           )
           VALUES
           (
               @Description,
               @DisplayName,
               @ChartId,
               @QueryId,
               @XField,
               @YField,
               @SeriesField,
               @SizeField,
               @LowField,
               @HighField,
               @OpenField,
               @CloseField,
               @VolumeField,
               @CategoryField,
               @ValueField,
               @FromField,
               @ToField,
               @ChartOptionsJson,
               @XAxisTitle,
               @YAxisTitle,
               @ShowLegend,
               @IsStacked,
               @CreatedBy,
               @CreatedDate
           );
           
           SELECT CAST(SCOPE_IDENTITY() AS INT);
           ";


public static string InsertMappingFields => 
         $@"INSERT INTO [{AdminSchema}].ChartFieldMapping
           (
               ChartConfigurationId,
               QueryFieldName
           )
           VALUES
           (
               @ChartConfigurationId,
               @QueryFieldName
           );";

public static string Update => 
         $@"UPDATE [{AdminSchema}].ChartConfiguration
                 SET
                Description = @Description,
                DisplayName = @DisplayName,
                ChartId = @ChartId,
                QueryId = @QueryId,
                XField = @XField,
                YField = @YField,
                SeriesField = @SeriesField,
                SizeField = @SizeField,
                LowField = @LowField,
                HighField = @HighField,
                OpenField = @OpenField,
                CloseField = @CloseField,
                VolumeField = @VolumeField,
                CategoryField = @CategoryField,
                ValueField = @ValueField,
                FromField = @FromField,
                ToField = @ToField,
                ChartOptionsJson = @ChartOptionsJson,
                XAxisTitle = @XAxisTitle,
                YAxisTitle = @YAxisTitle,
                ShowLegend = @ShowLegend,
                IsStacked = @IsStacked,
                ModifiedBy = @ModifiedBy,
                ModifiedDate = @ModifiedDate
            WHERE Id = @Id";
       
        #endregion

        #region DELETE

        
public static string Delete => 
         $@"DELETE
           FROM [{AdminSchema}].ChartFieldMapping
           WHERE ChartConfigurationId = @Id;

          DELETE
           FROM [{AdminSchema}].ChartConfiguration
           WHERE Id = @Id;";
       
public static string DeleteOldMapping => 
         $@"DELETE
            FROM [{AdminSchema}].ChartFieldMapping
            WHERE ChartConfigurationId = @ChartConfigurationId;";
                #endregion

    }
}