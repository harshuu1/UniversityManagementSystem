using Application.Modules.Chart.Queries;
using Dapper;
using DTOs.Chart;
using Entities.Models.Auth;
using Entities.Models.Chart;
using Entities.Models.Request;
using Entities.Models.Response;
using Interfaces;
using Microsoft.Data.SqlClient;
using Services;
using System.Data;
using System.Text.RegularExpressions;
using static DapperDB.DapperDbContext;

namespace Repositories
{
    public class ChartConfigRepository(DbContext context, UserInfo userInfo) : IChartConfig
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<IEnumerable<ChartModel>> GetAll()
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<ChartModel>(ChartSQLQuery.GetAll);
        }

        public async Task<ChartConfigrationDto?> GetById(int id)
        {

            using var connection = _context.CreateConnection();
            connection.Open();

            using var multi = await connection.QueryMultipleAsync(ChartSQLQuery.GetById, new { Id = id });

            var config = await multi.ReadSingleOrDefaultAsync<ChartConfigrationDto>();
            if (config is null)
                return null;

            config.SelectedFields = (await multi.ReadAsync<string>()).ToList();

            return config;
        }

        public async Task<List<Dictionary<string, object>>> GetFields(int queryId)
        {
            using var connection = (SqlConnection)_context.CreateConnection();
            await connection.OpenAsync();

            // 1. Get dynamic SQL
            string? sqlQuery = await connection.ExecuteScalarAsync<string?>(ChartSQLQuery.GetPredefinedQueryById, new { Id = queryId });

            if (string.IsNullOrWhiteSpace(sqlQuery))
                return [];

            // 2. Schema extraction
            using var schemaCmd = new SqlCommand(sqlQuery, connection);
            using var reader = await schemaCmd.ExecuteReaderAsync(CommandBehavior.SchemaOnly);

            var schemaTable = reader.GetSchemaTable();
            if (schemaTable == null)
                return new List<Dictionary<string, object>>();

            return [.. schemaTable.Rows.Cast<DataRow>()
                .Select(row => new Dictionary<string, object>
                {
                    ["fieldName"] = row["ColumnName"]?.ToString() ?? "",
                    ["dataType"] = row["DataTypeName"]?.ToString() ?? ""
                })];
        }

        public async Task<List<Dictionary<string, object>>> GetUsage(int chartConfigurationId)
        {
            using var connection = _context.CreateConnection();

            var result = await connection.QueryAsync(ChartSQLQuery.GetUsage, new { ChartConfigurationId = chartConfigurationId });

            var list = result
                .Select(row => ((IDictionary<string, object>)row)
                    .ToDictionary(kvp => kvp.Key, kvp => kvp.Value))
                .ToList();

            // Apply "+X more..." logic
            int maxVisible = 3;

            if (list.Count > maxVisible)
            {
                int remaining = list.Count - maxVisible;
                var visibleList = list.Take(maxVisible).ToList();

                // Add a special "+X more..." row
                visibleList.Add(new Dictionary<string, object>
                {
                    { "Id", DBNull.Value },
                    { "DashboardProfileName", $"+{remaining} more..." },
                    { "ChartConfigurationId", chartConfigurationId }
                });

                return visibleList;
            }

            return list;
        }

        public async Task<bool> IsChartConfigurationExistsAsync(string displayName, int id)
        {
            using var connection = _context.CreateConnection();

            int count = await connection.ExecuteScalarAsync<int>(ChartSQLQuery.CheckChartConfigurationExists, new { DisplayName = displayName, Id = id });

            return count > 0;
        }


        #region GENERATE CHART

        public async Task<dynamic?> GetConfig(int configId)
        {
            using var conn = _context.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync(ChartSQLQuery.GetConfigurationById, new { Id = configId });
        }

        public async Task<List<dynamic>> RunSql(string sql)
        {
            using var conn = _context.CreateConnection();
            var data = await conn.QueryAsync<dynamic>(sql);
            return data.ToList();
        }

        public async Task<List<string>> GetMappedFields(int configId)
        {
            using var conn = _context.CreateConnection();
            var fields = await conn.QueryAsync<string>(ChartSQLQuery.GetMappingFieldsById, new { Id = configId });
            return fields.ToList();
        }

        #endregion

        #endregion

        #region POST & PUT

        public async Task<Response> GetPagedListAsync(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "f.Id",
                ["chartid"] = "f.ChartId",
                ["queryid"] = "f.QueryId",
                ["chartname"] = "a.Name",
                ["queryname"] = "pq.Name",
                ["displayname"] = "f.DisplayName"
            };
            string sql = GridQueryBuilder.BuildGetAllQuery(request, ChartSQLQuery.BaseQuery, ChartSQLQuery.CountQuery, orderBy:"f.Id",fieldMappings:fieldMappings);
            using var connection = _context.CreateConnection();
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var data = await multi.ReadAsync<GridChartConfigrationDto>();
            var total = await multi.ReadSingleAsync<int>();
            return new Response(data.ToList(), [], total, false);
        }

        public async Task<int> Create(ChartConfiguration config, List<string> selectedFields)
        {
            using var con = _context.CreateConnection();

            if (con is SqlConnection sqlCon)
                await sqlCon.OpenAsync();
            else
                con.Open();

            using var tran = con.BeginTransaction();

            try
            {
                config.CREATEDBY = _userInfo.UserId;
                config.CREATEDDATE = DateTime.UtcNow;

                var newId = await con.ExecuteScalarAsync<int>(ChartSQLQuery.Create, config, tran);

                if (newId <= 0)
                {
                    tran.Rollback();
                    return 0;
                }

                // Insert mapping fields
                if (selectedFields?.Any() == true)
                {
                    var parameters = selectedFields
                        .Where(f => !string.IsNullOrWhiteSpace(f))
                        .Select(f => new { ChartConfigurationId = newId, QueryFieldName = f.Trim() });

                    await con.ExecuteAsync(ChartSQLQuery.InsertMappingFields, parameters, tran);
                }

                tran.Commit();
                return newId;
            }
            catch
            {
                tran.Rollback();
                return 0;
            }
        }

        public async Task<bool> Update(ChartConfiguration config, List<string> selectedFields)
        {
            using var con = _context.CreateConnection();

            if (con is SqlConnection sqlCon)
                await sqlCon.OpenAsync();
            else
                con.Open();

            using var tran = con.BeginTransaction();

            try
            {
                config.MODIFIEDBY = _userInfo.UserId;
                config.MODIFIEDDATE = DateTime.UtcNow;

                var affectedRows = await con.ExecuteAsync(ChartSQLQuery.Update, config, tran);

                if (affectedRows == 0)
                {
                    tran.Rollback();
                    return false;
                }

                // Clear old mappings
                await con.ExecuteAsync(ChartSQLQuery.DeleteOldMapping, new { ChartConfigurationId = config.ID }, tran);

                // Insert new selected fields IF ANY
                if (selectedFields?.Any() == true)
                {
                    var cleanFields = selectedFields
                        .Where(f => !string.IsNullOrWhiteSpace(f))
                        .Select(f => new { ChartConfigurationId = config.ID, QueryFieldName = f.Trim() })
                        .ToList();

                    await con.ExecuteAsync(ChartSQLQuery.InsertMappingFields, cleanFields, tran);
                }

                tran.Commit();
                return true;
            }
            catch
            {
                tran.Rollback();
                return false; 
            }
        }

        #endregion

        #region DELETE

        public async Task<bool> Delete(int id)
        {
            using var connection = _context.CreateConnection();
            int res = await connection.ExecuteAsync(ChartSQLQuery.Delete, new { id });
            return res > 0;
        }

        #endregion

    }
}