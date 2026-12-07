using Entities.Enums;

namespace Application.Modules.ValueMapper.Queries
{
    public class ValueMapperSQLQuery
    {
public static string GetIdsQuery(string tableName) =>
      
           $@"SELECT
                    ID
                FROM
                    [{tableName}]
                ORDER BY
                    ID
";

        //   public static string GetIdsQuery(string tableName) =>
        //$@"SELECT ID FROM[{DatabaseSchema.Admin}].[{tableName}] ORDER BY ID";
    }
}
