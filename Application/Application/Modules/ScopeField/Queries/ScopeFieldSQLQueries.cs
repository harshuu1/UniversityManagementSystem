using Entities.Enums;

namespace Application.Modules.ScopeField.Queries
{
    public class ScopeFieldSQLQueries
    {
        private static readonly string AdminConfig = DatabaseSchema.Config.ToString();
        public static string GetScopedFieldsByTableId => $@"
                                                    SELECT                                                   
                                                        fd.[Name] AS [ScopefieldName]
                                                    FROM [{AdminConfig}].ScopeDisplayFields  sf
                                                    INNER JOIN [{AdminConfig}].FieldDefination fd
                                                        ON sf.[FieldDefinationID] = fd.[ID]
                                                    INNER JOIN [{AdminConfig}].TableDefination td
                                                        ON sf.[TableDefinationID] = td.[ID]
                                                    WHERE td.[ID] = @TableId
                                                    ORDER BY td.[Name], fd.[Name];
                                                ";

        public static string GetScopefieldDataById = $@"
                                                SELECT 
                                                    'SELECT ID, ' + STRING_AGG(QUOTENAME(fd.[Name]), ',') +
                                                    ' FROM app.' + QUOTENAME(td.[Name])
                                                FROM config.ScopeDisplayFields  sf
                                                INNER JOIN config.FieldDefination fd
                                                    ON sf.FieldDefinationID = fd.ID
                                                INNER JOIN config.TableDefination td
                                                    ON sf.TableDefinationID = td.ID
                                                WHERE td.ID = @TableId
                                                GROUP BY td.Name;
                                            ";

        public static string GetTableWithIslookup => $@"
                                                SELECT td.[Id], td.[Name] 
                                                FROM [{AdminConfig}].TableDefination td
                                                WHERE td.[IsLookup] = 1;";


        public static string GetTableNameById => @"
                                                SELECT Name
                                                FROM config.TableDefination
                                                WHERE Id = @TableId";

        public static string DeleteScope => @"
                                                DELETE FROM app.{0}_Scope
                                                WHERE UserId = @UserId";

        public static string InsertScope => @"
                                                INSERT INTO app.{0}_Scope
                                                ({0}ID, UserId, CreatedBy, CreatedDate)
                                                VALUES
                                                (@EntityValue, @UserId, @CreatedBy, GETUTCDATE())";


        public static string GetSavedScope(string tableName) => $@"
                                                SELECT [{tableName}ID] AS ScopeName
                                                FROM [app].[{tableName}_Scope]
                                                WHERE [UserId] = @UserId";
    }
}
