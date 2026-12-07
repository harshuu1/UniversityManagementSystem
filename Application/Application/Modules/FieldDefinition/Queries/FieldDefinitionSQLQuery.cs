using Entities.Enums;

namespace Application.Modules.FieldDefinition.Queries
{
    public class FieldDefinitionSQLQuery
    {
        private static string AdminConfig = DatabaseSchema.Config.ToString();
        #region GET

      
public static string GetFieldsByTable =>
    $@"SELECT
        ID,
        Name
      FROM
        [{AdminConfig}].FieldDefination
      WHERE
        TableId = @TableId
";
        #endregion

    }
}
