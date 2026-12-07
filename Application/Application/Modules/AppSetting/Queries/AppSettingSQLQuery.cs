using DocumentFormat.OpenXml.Wordprocessing;
using Entities.Enums;
using Microsoft.AspNetCore.Http.HttpResults;
using Telerik.Windows.Documents.Spreadsheet.Expressions.Functions;

namespace Application.Modules.AppSetting.Queries
{
    public class AppSettingSQLQuery
    {
        private static string AdminSchema = DatabaseSchema.Admin.ToString();

        #region GET
       


public static string GetById => 
            $@" SELECT * 
             FROM [{AdminSchema}].AppSetting   
             WHERE Id = @id";

       

public static string CheckAppSettingExists => 
            $@"SELECT COUNT(1)
             FROM [{AdminSchema}].AppSetting
             WHERE Name = @Name
             AND Id != @Id";

        #region Filteration Query

public static string CountQuery => 
            $@"SELECT
             COUNT(*)
             FROM [{AdminSchema}].AppSetting";

public static string  BaseQuery => 
            $@"SELECT
             aps.Id,
             aps.Name,
             aps.Value
             FROM [{AdminSchema}].AppSetting AS aps";

        #endregion Filteration Query

        #endregion

        #region POST & PUT

       
public static string Create => 
            $@"INSERT INTO [{AdminSchema}].AppSetting
             (
               Name,
               Value,
               Description,
               CreatedBy,
               CreatedDate
             )
             VALUES
             (
               @Name,
               @Value,
               @Description,
               @CreatedBy,
               @CreatedDate
             );
           
             SELECT CAST(SCOPE_IDENTITY() AS INT);
";


public static string Update => 
            $@" UPDATE [{AdminSchema}].AppSetting
                SET 
                    Name = @Name,
                    Value = @Value,
                    Description = @Description,
                    ModifiedBy = @ModifiedBy,
                    ModifiedDate = @ModifiedDate
                WHERE ID = @Id;
            ";

        #endregion

         #region DELETE

public static string Delete => 
            $@"DELETE
             FROM [{AdminSchema}].AppSetting
              WHERE Id = @Id";
        #endregion

    }
}