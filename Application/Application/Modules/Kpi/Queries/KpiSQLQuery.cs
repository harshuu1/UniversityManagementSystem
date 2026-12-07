using Entities.Enums;

namespace Application.Modules.Kpi.Queries
{
    public class KpiSQLQuery
    {

        private static string AdminSchema = DatabaseSchema.Admin.ToString();

        #region GET 

public static string GetAllQuery =
               $@"SELECT 
                            tbl.Id,
                            tbl.KPITitle,
                            tbl.DisplayName,
                            PD.Name AS kpiQuery,
                            tbl.GoalValue,
                            tbl.ActualValue,
                            tbl.Threshold,
                            tbl.PredefinedQueryId,
                            tbl.LinkedReportId,
                            R.Name AS LinkedReportName,
                            tbl.LinkedFormId,
                            td.Name AS LinkedFormTableName,
                            CF.Name AS LinkedFormName,
                            tbl.CreatedBy,
                            tbl.ModifiedBy,
                            tbl.CreatedDate,
                            tbl.ModifiedDate,
                            CASE 
                                WHEN tbl.GoalValue >= tbl.Threshold THEN 
                                    CASE 
                                        WHEN tbl.ActualValue >= tbl.GoalValue THEN 2 
                                        WHEN tbl.ActualValue >= tbl.Threshold THEN 1 
                                        ELSE 0 
                                    END 
                                WHEN tbl.Threshold > tbl.GoalValue THEN
                                    CASE 
                                        WHEN tbl.ActualValue > tbl.Threshold THEN 0 
                                        WHEN tbl.ActualValue > tbl.GoalValue THEN 1 
                                        ELSE 2 
                                    END 
                                ELSE 0 
                            END AS KpiStatus
                            FROM [{AdminSchema}].Kpi tbl
                            LEFT JOIN [{AdminSchema}].PredefinedQueries PD 
                              ON PD.Id = tbl.PredefinedQueryId
                            LEFT JOIN [{AdminSchema}].Report R
                              ON R.Id = tbl.LinkedReportId
                            LEFT JOIN [config].ClientForm CF
                              ON CF.ID = TRY_CAST(tbl.LinkedFormId AS INT)
                            LEFT JOIN [config].TableDefination td
                              ON td.ID = CF.TableId";

public static  string GetKpiById =
               $@"SELECT 
                                k.*,
                                p.*
                                FROM [{AdminSchema}].Kpi k
                                INNER JOIN [{AdminSchema}].PredefinedQueries p
                                ON p.Id = k.PredefinedQueryId
                                WHERE k.Id = @Id;";

public static  string GetKpiUsageQuery =
               $@"SELECT 
                                       DK.KpiId,
                                       DP.Name AS DashboardProfileName
                                       FROM [{AdminSchema}].DashboardKpiGrid DK
                                       INNER JOIN [{AdminSchema}].DashboardProfile DP
                                        ON DK.DashboardProfileId = DP.Id
                                       WHERE DK.KpiId = @KpiId;";
public static  string GetKpiActualValue =
               $@"SELECT ActualValue
                                        FROM [{AdminSchema}].Kpi
                                        WHERE Id = @Id;";


public static  string GetDynamicQueryById =
                $@"SELECT DynamicQuery
                                         FROM [{AdminSchema}].PredefinedQueries
                                         WHERE Id = @Id;";

public static string CheckKpiExists=>  
                $@"SELECT COUNT(1) 
                                     FROM [{AdminSchema}].Kpi 
                                     WHERE DisplayName = @DisplayName AND Id != @Id";

        #region Filteratiom Query

public static string CountQuery =
               $@"SELECT COUNT(*)
                                     FROM [{AdminSchema}].Kpi k
                                     LEFT JOIN [{AdminSchema}].PredefinedQueries pdk
                                         ON pdk.Id = k.PredefinedQueryId
                                     LEFT JOIN [config].ClientForm cf
                                         ON cf.ID = TRY_CAST(k.LinkedFormId AS INT)
                                     LEFT JOIN [config].TableDefination td
                                         ON td.ID = cf.TableId
    ";
public static string BaseQuery =
               $@"SELECT 
                                          k.Id,
                                          k.DisplayName,
                                          k.KPITitle,
                                          k.GoalValue,
                                          k.Threshold,
                                          k.ActualValue,
                                          k.LinkedReportId,
                                          r.Name AS LinkedReportName,
                                          k.LinkedFormId,
                                          td.Name AS LinkedFormTableName,
                                          cf.Name AS LinkedFormName, 
                                          pdk.Name AS KPIQuery,
                                             CASE 
                                                            WHEN GoalValue >= Threshold THEN 
                                                                CASE 
                                                                    WHEN ActualValue >= GoalValue THEN 2 
                                                                    WHEN ActualValue >= Threshold THEN 1 
                                                                    ELSE 0 
                                                                END 
                                                            ELSE 
                                                                CASE 
                                                                    WHEN ActualValue > Threshold THEN 0 
                                                                    WHEN ActualValue > GoalValue THEN 1 
                                                                    ELSE 1 
                                                                END 
                                                        END AS Status
                                      FROM [{AdminSchema}].Kpi k
                                      LEFT JOIN [{AdminSchema}].PredefinedQueries pdk
                                          ON pdk.Id = k.PredefinedQueryId
                                      
                                      LEFT JOIN [{AdminSchema}].Report r
                                          ON r.Id = k.LinkedReportId
                                      
                                      LEFT JOIN [config].ClientForm cf
                                          ON cf.ID = TRY_CAST(k.LinkedFormId AS INT)
                                      
                                      LEFT JOIN [config].TableDefination td
                                         ON td.ID = cf.TableId";

        #endregion Filteratiom Query

        #endregion

        #region POST & PUT

public static string InsertKpi = 
               $@"INSERT INTO [{AdminSchema}].Kpi 
                                     (
                                         DisplayName, 
                                         KPITitle, 
                                         GoalValue, 
                                         Threshold, 
                                         PredefinedQueryId, 
                                         LinkedReportId,
                                         LinkedFormId,
                                         CreatedBy, 
                                         CreatedDate, 
                                         ActualValue
                                     )
                                     VALUES 
                                     (
                                         @DisplayName, 
                                         @KPITitle, 
                                         @GoalValue, 
                                         @Threshold, 
                                         @PredefinedQueryId, 
                                         @LinkedReportId,
                                         @LinkedFormId,
                                         @CreatedBy, 
                                         @CreatedDate, 
                                         @ActualValue
                                     );
                                     SELECT CAST(SCOPE_IDENTITY() AS INT);";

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
                                      );";

public static string UpdateKpi =
               $@"UPDATE [{AdminSchema}].Kpi 
                                   SET 
                                   KPITitle = @KPITitle,
                                   DisplayName = @DisplayName,
                                   GoalValue = @GoalValue,
                                   Threshold = @Threshold,
                                   PredefinedQueryId = @PredefinedQueryId,
                                   LinkedReportId = @LinkedReportId,
                                   LinkedFormId = @LinkedFormId,
                                   ActualValue = @ActualValue,
                                   ModifiedBy = @ModifiedBy,
                                   ModifiedDate = @ModifiedDate
                                   WHERE Id = @Id;";


public static string InsertNewMeasurement =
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
                                     );";
        #endregion

        #region DELETE

public static  string DeleteKpi =
               $@"DELETE 
                            FROM [{AdminSchema}].Kpi
                            WHERE Id = @Id;";

        #endregion

    }
}
