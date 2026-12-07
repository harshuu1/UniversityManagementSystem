using Entities.Enums;

namespace Application.Modules.TableDefination.Queries
{
    public class TableDefinationSQLQueries
    {

        private static string AdminConfig = DatabaseSchema.Config.ToString();

public static string GetTables => 
       $@"SELECT
           *
           FROM
           [{AdminConfig}].TableDefination
";
       
public static string GetFieldsList => 
       $@"SELECT
          COLUMN_NAME
          FROM
          INFORMATION_SCHEMA.COLUMNS
          WHERE
          TABLE_NAME = @tableName
";




    }

}
 