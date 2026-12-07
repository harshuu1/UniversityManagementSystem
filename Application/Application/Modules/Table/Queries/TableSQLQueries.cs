using Entities.Enums;

namespace Application.Modules.Table.Queries
{
    public class TableSQLQueries
    {
        public static string ConfigSchema = DatabaseSchema.Config.ToString();
        #region GET
        public static string GetAllTables = 
         $@"SELECT *
            FROM [{ConfigSchema}].TableDefination;";
      
        public static string GetAllFieldsByTableName =
          @"SELECT COLUMN_NAME
            FROM INFORMATION_SCHEMA.COLUMNS
            WHERE TABLE_NAME = @tableName;";
        #endregion
    }
}
