using Application.Modules.ScopeField.Queries;
using Dapper;
using DTOs.ScopeFields;
using Entities.Models.Auth;
using Entities.Models.ScopeFields;
using Entities.Models.Table;
using Interfaces;
using static DapperDB.DapperDbContext;

namespace Repositories
{
    public class ScopeFieldRepository(DbContext context, UserInfo userInfo) : IScopeField
    {
        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<List<TableModel>> GetTableswithIsLookup()
        {
            //var query = "SELECT * FROM TableDefination";
            using var connection = _context.CreateConnection();
            var result = await connection.QueryAsync<TableModel>(ScopeFieldSQLQueries.GetTableWithIslookup);
            return result.ToList();

        }
        public async Task<ScopeFieldsModel> GetScopedTableData(int tableId)
        {
            using var connection = _context.CreateConnection();

            var columns = (await connection.QueryAsync<string>(
                ScopeFieldSQLQueries.GetScopedFieldsByTableId,
                new { TableId = tableId }))
                .ToList();

            if (!columns.Any())
                return new ScopeFieldsModel();

            var dynamicSql = await connection.ExecuteScalarAsync<string>(
                ScopeFieldSQLQueries.GetScopefieldDataById,
                new { TableId = tableId });

            if (string.IsNullOrEmpty(dynamicSql))
                return new ScopeFieldsModel();

            // 4️⃣ Execute Dynamic SQL
            var data = (await connection.QueryAsync(dynamicSql))
                .Select(row => (IDictionary<string, object>)row)
                .Select(d => new Dictionary<string, object>(d))
                .ToList();

            return new ScopeFieldsModel
            {
                Columns = columns,
                Data = data
            };
        }
        public async Task<List<ScopeFieldSaveDTO>> GetSavedScopeByUserIdAsync(int userId)
        {
            using var connection = _context.CreateConnection();
            var tables = await connection.QueryAsync<TableModel>(ScopeFieldSQLQueries.GetTableWithIslookup);

            var result = new List<ScopeFieldSaveDTO>();

            foreach (var table in tables)
            {
                if (string.IsNullOrEmpty(table.Name)) continue;

                try
                {
                    var query = ScopeFieldSQLQueries.GetSavedScope(table.Name);
                    var fieldIds = (await connection.QueryAsync<int>(query, new { UserId = userId }))
                                    .ToList();

                    if (fieldIds.Count == 0) continue;

                    result.Add(new ScopeFieldSaveDTO
                    {
                        TableId = table.ID,
                        UserId = userId,
                        Values = fieldIds.ToList()
                    });
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[ScopeField] Skipping {table.Name}_Scope: {ex.Message}");
                }
            }

            return result;
        }


        #endregion

        #region POST

        public async Task SaveScope(List<ScopeFieldSaveDTO> scopes)
        {
            using var connection = _context.CreateConnection();

            var userId = scopes.FirstOrDefault()?.UserId;

            // DELETE OLD DATA
            var tables = await connection.QueryAsync<TableModel>(
                ScopeFieldSQLQueries.GetTableWithIslookup);

            foreach (var table in tables)
            {
                if (string.IsNullOrEmpty(table.Name)) continue;

                var deleteQuery = string.Format(
                    ScopeFieldSQLQueries.DeleteScope,
                    table.Name);

                await connection.ExecuteAsync(deleteQuery, new { UserId = userId });
            }

            // INSERT NEW DATA
            foreach (var scope in scopes)
            {
                var tableName = await connection.ExecuteScalarAsync<string>(
                    ScopeFieldSQLQueries.GetTableNameById,
                    new { scope.TableId });

                if (string.IsNullOrEmpty(tableName))
                    continue;

                var insertQuery = string.Format(
                    ScopeFieldSQLQueries.InsertScope,
                    tableName);


                var parameters = scope.Values.Select(v => new
                {
                    EntityValue = v,
                    UserId = scope.UserId,


                    CreatedBy = _userInfo.UserId,

                });

                await connection.ExecuteAsync(insertQuery, parameters);
            }
        }

        #endregion

    }

}
