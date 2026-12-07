using Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Modules.Report.Queries
{
    public class ReportSQLQuery
    {

        private static string AdminSchema = DatabaseSchema.Admin.ToString();

        #region GET

        
public static string GetReportById =>
          $@"SELECT 
                r.Id,
                r.Name,
                r.Description,
                r.FileName,
                r.ReportName,
                r.ReportType,
                r.ReportCategoryId,
                c.Name AS CategoryName,
                r.CreatedBy,
                r.CreatedDate,
                r.ModifiedBy,
                r.ModifiedDate,
                STRING_AGG(rl.Name, ', ') AS RoleNames
            FROM [{AdminSchema}].Report r
            LEFT JOIN [{AdminSchema}].ReportCategory c 
                ON r.ReportCategoryId = c.Id
            LEFT JOIN [{AdminSchema}].ReportRole rr 
                ON r.Id = rr.ReportId
            LEFT JOIN [{AdminSchema}].Role rl 
                ON rr.RoleId = rl.Id
            WHERE r.Id = @Id
            GROUP BY  
                r.Id,
                r.Name,
                r.Description,
                r.FileName,
                r.ReportName,
                r.ReportType,
                r.ReportCategoryId,
                c.Name,
                r.CreatedBy,
                r.CreatedDate,
                r.ModifiedBy,
                r.ModifiedDate;
            
            SELECT 
                RoleId
            FROM [{AdminSchema}].ReportRole
            WHERE ReportId = @Id;";



        //        public static string GetTypeBasedReport = $@"
        //SELECT * FROM Report
        //WHERE 
        //    (@IsCheckReportType = 1 AND ReportType = {(int)Entities.Enums.ReportType.Barcode})
        //    OR (@IsCheckReportType = 0)
        //ORDER BY Name ASC";

public static string GetTypeBasedReport(bool? flag) =>
        $@"SELECT
                *
                FROM [{AdminSchema}].Report" +
                (flag == true ? $" WHERE ReportType = {(int)Entities.Enums.ReportType.Barcode}" : "") +
                " ORDER BY Name ASC";


public static string CheckReportExists => 
        $@"SELECT COUNT(1)
                  FROM [{AdminSchema}].Report
                  WHERE Name = @Name
                  AND Id != @Id";

        #region Filteration Query
public static string CountQuery => 
        $@"SELECT COUNT(*)
               FROM [{AdminSchema}].Report r
               INNER JOIN [{AdminSchema}].ReportCategory rc
                   ON r.ReportCategoryId = rc.ID";
public static string BaseQuery => 
         $@"SELECT
               r.Name,
               r.ID,
               r.ReportCategoryId,
               r.ReportType,
               r.FileName AS fileName,
               r.ReportName AS reportName,
               rc.Name AS categoryName
           FROM [{AdminSchema}].Report r
           INNER JOIN [{AdminSchema}].ReportCategory rc
               ON r.ReportCategoryId = rc.ID";
        #endregion Filteration Query

        #endregion

        #region POST & PUT



        public static string CreateReport = 
         $@"INSERT INTO [{AdminSchema}].Report
               (
                   Name,
                   Description,
                   FileName,
                   ReportCategoryId,
                   ReportName,
                   ReportType,
                   CreatedBy,
                   CreatedDate
               )
               VALUES
               (
                   @Name,
                   @Description,
                   @FileName,
                   @ReportCategoryId,
                   @ReportName,
                   @ReportType,
                   @CreatedBy,
                   @CreatedDate
               );
               
               SELECT CAST(SCOPE_IDENTITY() AS INT);";

       
public static string CreateReportRole = 
         $@"INSERT INTO [{AdminSchema}].ReportRole
              (
                  ReportId,
                  RoleId
              )
              VALUES
              (
                  @ReportId,
                  @RoleId
              );";

public static string updateReport = 
         $@" UPDATE [{AdminSchema}]. Report
              SET 
              Name = @Name,
              Description = @Description,
              FileName = @FileName,
              ReportName=@ReportName,
              ReportType = @ReportType,
              ReportCategoryId = @ReportCategoryId,
              ModifiedDate = @ModifiedDate,
              ModifiedBy = @ModifiedBy
              WHERE Id = @ID";

        #endregion

        #region DELETE
       
public static string DeleteReportRole = 
         $@"DELETE
           FROM [{AdminSchema}].ReportRole
           WHERE ReportId = @ReportId";
       
public static string DeleteReport = 
         $@"DELETE
             FROM [{AdminSchema}].Report
             WHERE Id = @Id";

        #endregion

    }
}
