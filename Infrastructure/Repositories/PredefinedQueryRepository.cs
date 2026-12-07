using Application.Modules.PredefinedQuery.Queries;
using Dapper;
using DTOs.PredefindQuery;
using Entities.Models.Auth;
using Entities.Enums;
using Entities.Models.FieldDefination;
using Entities.Models.Kpi;
using Entities.Models.PredefinedQuery;
using Entities.Models.Request;
using Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.RegularExpressions;
using static DapperDB.DapperDbContext;
using Services;
using Entities.Models.Response;


namespace Repositories
{
    public class PredefinedQueryRepository(DbContext context, UserInfo userInfo) : IPredefinedQueryRepository
    {

        #region MEMBER VARIABLES
        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET
        public async Task<IEnumerable<DetailQueryDto>> GetReportDetailQuery(
int currentQueryId
)
        {
            using var connection = _context.CreateConnection();

            var result = await connection.QueryAsync<DetailQueryDto>(
                PredefinedQuerySQLQuery.GetReportingQueriesBase,
                new
                {
                    CurrentQueryId = currentQueryId,
                    QueryTypeId = (int)QueryTypesEnum.Reports,
                    DetailRole = (int)QueryRoleEnum.Detail
                }
            );

            return result.ToList();
        }
        public async Task<IEnumerable<PredefinedQueryModel>> GetAll(int? queryTypeId = null)
        {
            using var connection = _context.CreateConnection();
            var sqlConn = (SqlConnection)connection;
            await sqlConn.OpenAsync();

            var sql = PredefinedQuerySQLQuery.GetAll;

            if (queryTypeId.HasValue)
            {
                sql += " WHERE QueryTypeId = @QueryTypeId";
                return await connection.QueryAsync<PredefinedQueryModel>(sql, new { QueryTypeId = queryTypeId });
            }

            return await connection.QueryAsync<PredefinedQueryModel>(sql);
        }
        public async Task<PredefinedQueryDto> GetById(int id)
        {
            using var connection = _context.CreateConnection();

            var result = await connection.QueryFirstOrDefaultAsync<PredefinedQueryDto>(
                PredefinedQuerySQLQuery.GetById,
                new { Id = id }
            );

            if (result == null)
                throw new KeyNotFoundException($"Predefined Query with ID {id} not found.");

    //  Load child queries (MultiSelect support)
            var detailQueryIds = await connection.QueryAsync<int>(
                PredefinedQuerySQLQuery.GetDetailIdsByHeaderId,
                new { HeaderQueryId = id }
            );

            result.DetailQueryIds = detailQueryIds.ToList();

            return result;
        }

        public async Task<IEnumerable<FieldTypeModel>> GetFieldTypes()
        {
            using var connection = _context.CreateConnection();
            var sqlConn = (SqlConnection)connection;
            await sqlConn.OpenAsync();
            return await connection.QueryAsync<FieldTypeModel>(PredefinedQuerySQLQuery.GetFieldTypes);
        }

        public async Task<IEnumerable<PredefinedQueryModel>> GetPredefinedQueries()
        {
            using var connection = _context.CreateConnection();
            var sqlConn = (SqlConnection)connection;
            await sqlConn.OpenAsync();
            return await connection.QueryAsync<PredefinedQueryModel>(
                PredefinedQuerySQLQuery.GetForDropdown);
        }

        public async Task<IEnumerable<PredefinedQueryDto>> ExecuteParentSearchAsync(string searchText)
        {
            using var connection = _context.CreateConnection();

            return await connection.QueryAsync<PredefinedQueryDto>(
             PredefinedQuerySQLQuery.ParentSearchQuery,
             new { SearchText = searchText, DetailRole = (int)QueryRoleEnum.Detail }
         );
        }

        public async Task<Response> GetPagedListAsync(Request request)
        {
            var searchText = GetSearchText(request);

            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["name"] = "PQ.Name",
                ["dynamicQuery"] = "PQ.DynamicQuery",
                ["queryDescription"] = "PQ.QueryDescription",
                ["queryTypeName"] = "QT.Name"
            };

            using var connection = _context.CreateConnection();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                var sql = GridQueryBuilder.BuildGetAllQuery(
       request,
       PredefinedQuerySQLQuery.BaseQuery + " WHERE NOT EXISTS (SELECT 1 FROM [admin].PredefinedQueryDetails pqd WHERE pqd.DetailQueryId = PQ.ID)",
       PredefinedQuerySQLQuery.CountQuery + " WHERE NOT EXISTS (SELECT 1 FROM [admin].PredefinedQueryDetails pqd WHERE pqd.DetailQueryId = PQ.ID)",
       orderBy: "PQ.ID",
       fieldMappings: fieldMappings
   );

                using var multi = await connection.QueryMultipleAsync(sql, request);
                var data = (await multi.ReadAsync<PredefinedQueryGridDto>()).ToList();
                var total = await multi.ReadSingleAsync<int>();

                foreach (var parent in data)
                    parent.HasChildren = await HasChildrenAsync(connection, parent.Id);

                return new Response(data, null, total, false);
            }

            // Check if any child matches
            var hasChildMatch = await connection.ExecuteScalarAsync<int?>(
                PredefinedQuerySQLQuery.ChildSearchExistsQuery,
                new { SearchText = searchText }
            );

            if (!hasChildMatch.HasValue || hasChildMatch.Value == 0)
            {
                var sql = GridQueryBuilder.BuildGetAllQuery(
       request,
       PredefinedQuerySQLQuery.BaseQuery + " WHERE NOT EXISTS (SELECT 1 FROM [admin].PredefinedQueryDetails pqd WHERE pqd.DetailQueryId = PQ.ID)",
       PredefinedQuerySQLQuery.CountQuery + " WHERE NOT EXISTS (SELECT 1 FROM [admin].PredefinedQueryDetails pqd WHERE pqd.DetailQueryId = PQ.ID)",
       orderBy: "PQ.ID",
       fieldMappings: fieldMappings
   );

                using var multi = await connection.QueryMultipleAsync(sql, request);
                var data = (await multi.ReadAsync<PredefinedQueryGridDto>()).ToList();
                var total = await multi.ReadSingleAsync<int>();

                foreach (var parent in data)
                    parent.HasChildren = await HasChildrenAsync(connection, parent.Id);

                return new Response(data, null, total, false);
            }

            //  CHILD MATCH → IN-MEMORY
            var allParents = await ExecuteParentSearchAsync(searchText);

            allParents = allParents.Where(p => p.QueryRole != QueryRoleEnum.Detail);

            var totalCount = allParents.Count();

            var pagedData = allParents
                .Skip(request.Skip)
                .Take(request.Take)
                .ToList();

            foreach (var parent in pagedData)
                parent.HasChildren = await HasChildrenAsync(connection, parent.Id);

            return new Response(pagedData, null, totalCount, false);
        }


        //  method to check if parent has children
        private async Task<bool> HasChildrenAsync(IDbConnection connection, int parentId)
        {
            var count = await connection.ExecuteScalarAsync<int>(
                PredefinedQuerySQLQuery.HasChildrenQuery,
                new { ParentId = parentId }
            );
            return count > 0;
        }
        public async Task<Response> GetChildrenPagedAsync(int parentId)
        {
            using var connection = _context.CreateConnection();
            using var multi = await connection.QueryMultipleAsync(
                PredefinedQuerySQLQuery.GetChildrenPagedQuery,
                new { ParentId = parentId }
            );

            var data = (await multi.ReadAsync<PredefinedQueryDto>()).ToList();
            var total = await multi.ReadSingleAsync<int>();

            return new Response(data, null, total, false);
        }



        private static string? GetSearchText(Request request)
        {
            return request?.Filter?.Filters?
                .FirstOrDefault()?.Value?.ToString();
        }

        public async Task<PredefinedQueryUsageDtoModel> GetPredefinedQueryUsage(int predefinedQueryId)
        {
            using var connection = _context.CreateConnection();
            var sqlConn = (SqlConnection)connection;
            await sqlConn.OpenAsync();

            var param = new { PredefinedQueryId = predefinedQueryId };

            var pdfReports = await connection.QueryAsync<ReferenceLinkDto>(
                PredefinedQuerySQLQuery.GetPdfReportUsage, param);

            var notifications = await connection.QueryAsync<ReferenceLinkDto>(
                PredefinedQuerySQLQuery.GetNotificationUsage, param);

            var kpis = await connection.QueryAsync<ReferenceLinkDto>(
                PredefinedQuerySQLQuery.GetKpiUsage, param);

            var charts = await connection.QueryAsync<ReferenceLinkDto>(
                PredefinedQuerySQLQuery.GetChartsUsage, param);

            var predefinedParameters = await connection.QueryAsync<ReferenceLinkDto>(
                PredefinedQuerySQLQuery.PredefinedParameters, param);

            var emailTemplates = await connection.QueryAsync<ReferenceLinkDto>(
                PredefinedQuerySQLQuery.GetEmailTemplateUsage, param);

            var fileIntegrations = await connection.QueryAsync<ReferenceLinkDto>(
                PredefinedQuerySQLQuery.GetFileIntegrationUsage, param);

            var restPushIntegrations = await connection.QueryAsync<ReferenceLinkDto>(
                PredefinedQuerySQLQuery.GetRestPushIntegrationUsage, param);

            var usedAsHeader = await connection.QueryAsync<ReferenceLinkDto>(
                PredefinedQuerySQLQuery.CheckIsUsedAsHeader, param);

            var usedAsDetail = await connection.QueryAsync<ReferenceLinkDto>(
                PredefinedQuerySQLQuery.CheckIsUsedAsDetail, param);

            return new PredefinedQueryUsageDtoModel
            {
                PdfReports           = pdfReports?.ToList()           ?? new(),
                Notifications        = notifications?.ToList()        ?? new(),
                KPIs                 = kpis?.ToList()                 ?? new(),
                Charts               = charts?.ToList()               ?? new(),
                PredefinedParameters = predefinedParameters?.ToList() ?? new(),
                EmailTemplates       = emailTemplates?.ToList()       ?? new(),
                FileIntegrations     = fileIntegrations?.ToList()     ?? new(),
                RestPushIntegrations = restPushIntegrations?.ToList() ?? new(),
                LinkedAsHeader       =  new(),
                LinkedAsDetail       =  new()
            };
        }

        public async Task<bool> IsPredefinedQueryExistsAsync(string name, int id)
        {
            using var connection = _context.CreateConnection();

            int count = await connection.ExecuteScalarAsync<int>(PredefinedQuerySQLQuery.CheckPredefinedQueryExists,new { Name = name, Id = id }
            );

            return count > 0;
        }

        /// <summary>
        /// NEW: Returns external references of a Detail query (excludes Header links).
        /// Used to warn user when they click X on a Detail tag in the MultiSelect
        /// while editing a Header query form.
        /// </summary>
        public async Task<PredefinedQueryUsageDtoModel> GetDetailQueryExternalUsagesAsync(int detailQueryId)
        {
            using var connection = _context.CreateConnection();

            var references = (await connection.QueryAsync<ReferenceLinkDto>(
                PredefinedQuerySQLQuery.GetDetailQueryExternalUsages,
                new { DetailQueryId = detailQueryId }
            )).ToList();

            // Split flat list into typed buckets for the frontend to consume
            // using the same PredefinedQueryUsageDtoModel shape already used
            // by the existing usage endpoint — no new DTO needed.
            return new PredefinedQueryUsageDtoModel
            {
                PdfReports           = references.Where(r => r.Type == "PDF Report").ToList(),
                Notifications        = references.Where(r => r.Type == "Notification").ToList(),
                KPIs                 = references.Where(r => r.Type == "KPI").ToList(),
                Charts               = references.Where(r => r.Type == "Chart").ToList(),
                PredefinedParameters = references.Where(r => r.Type == "Predefined Parameter").ToList(),
                EmailTemplates       = references.Where(r => r.Type == "Email Template").ToList(),
                FileIntegrations     = references.Where(r => r.Type == "File Integration").ToList(),
                RestPushIntegrations = references.Where(r => r.Type is "REST Push Integration"
                                                            or "REST Push Integration (Detail)").ToList(),
                // These two intentionally empty — junction links are NOT blockers
                LinkedAsHeader       = new(),
                LinkedAsDetail       = new()
            };
        }

        #endregion

        #region POST & PUT
        public async Task<int> Create(PredefinedQueryModel Model)
        {
            using var connection = _context.CreateConnection();
            var sqlConn = (SqlConnection)connection;
            await sqlConn.OpenAsync();

            using var transaction = sqlConn.BeginTransaction();
            try
            {
                Model.CREATEDDATE = DateTime.UtcNow;
                Model.CREATEDBY = _userInfo.UserId;

                int id = await sqlConn.QuerySingleAsync<int>(
                    PredefinedQuerySQLQuery.Create,
                    new
                    {
                        Model.Name,
                        Model.UsageDescription,
                        Model.QueryDescription,
                        Model.DynamicQuery,
                        Model.QueryTypeId,
                        Model.PageOffSet,
                        Model.PageSize,
                        Model.QueryRole,
                        CreatedBy   = Model.CREATEDBY,
                        CreatedDate = Model.CREATEDDATE
                    },
                    transaction
                );

                if (Model.QueryRole == QueryRoleEnum.Header
                && Model.DetailQueryIds != null
                && Model.DetailQueryIds.Any())
                {
                    await AssignDetailQueriesAsync(
                        sqlConn, transaction, id,
                        Model.DetailQueryIds,
                        Model.CREATEDBY ?? 0
                    );
                }

                transaction.Commit();
                return id;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
        public async Task<bool> Update(PredefinedQueryModel Model)
        {
            using var connection = _context.CreateConnection();
            var sqlConn = (SqlConnection)connection;
            await sqlConn.OpenAsync();
            using var transaction = sqlConn.BeginTransaction();

            try
            {
                Model.MODIFIEDDATE = DateTime.UtcNow;
                Model.MODIFIEDBY = _userInfo.UserId;

                var parameters = new
                {
                    Id = Model.ID,
                    Model.Name,
                    Model.UsageDescription,
                    Model.QueryDescription,
                    Model.DynamicQuery,
                    Model.QueryTypeId,
                    Model.PageOffSet,
                    Model.PageSize,
                    Model.QueryRole,
                    ModifiedBy   = Model.MODIFIEDBY,
                    ModifiedDate = Model.MODIFIEDDATE
                };

                int rows = await sqlConn.ExecuteAsync(
                    PredefinedQuerySQLQuery.Update,
                    parameters,
                    transaction
                );

                if (rows <= 0)
                    throw new KeyNotFoundException($"Predefined Query with ID {Model.ID} not found.");

                if (Model.DetailQueryIds != null)
                {
                    await ClearDetailQueriesAsync(sqlConn, transaction, Model.ID);

                    if (Model.QueryRole == QueryRoleEnum.Header && Model.DetailQueryIds.Any())
                    {
                        await AssignDetailQueriesAsync(
                            sqlConn, transaction, Model.ID,
                            Model.DetailQueryIds,
                            _userInfo.UserId ?? 0
                        );
                    }
                }

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        /// <summary>
        /// NEW: Inserts Detail IDs into junction table PredefinedQueryDetails
        /// with incrementing SortOrder. Called during Create and Update.
        /// Replaces old AssignChildrenAsync which did UPDATE ParentId.
        /// </summary>
        private async Task AssignDetailQueriesAsync(
            SqlConnection conn,
            SqlTransaction tx,
            int headerQueryId,
            IEnumerable<int> detailIds,
            int createdBy)
        {
            int sortOrder = 1;
            foreach (var detailId in detailIds)
            {
                await conn.ExecuteAsync(
                    PredefinedQuerySQLQuery.InsertHeaderDetail,
                    new
                    {
                        HeaderQueryId = headerQueryId,
                        DetailQueryId = detailId,
                        SortOrder     = sortOrder++,
                        CreatedBy     = createdBy
                    },
                    tx
                );
            }
        }

        /// <summary>
        /// NEW: Deletes all Detail links for a Header from junction table.
        /// Replaces old ClearExistingChildrenAsync which did UPDATE ParentId = NULL.
        /// </summary>
        private async Task ClearDetailQueriesAsync(
            SqlConnection conn,
            SqlTransaction tx,
            int headerQueryId)
        {
            await conn.ExecuteAsync(
                PredefinedQuerySQLQuery.ClearDetailsByHeaderId,
                new { HeaderQueryId = headerQueryId },
                tx
            );
        }

        #endregion

        #region DELETE

        public async Task<bool> Delete(int id)
        {
            using var connection = _context.CreateConnection();
            var sqlConn = (SqlConnection)connection;
            await sqlConn.OpenAsync();
            using var transaction = sqlConn.BeginTransaction();

            try
            {
                // ── Determine if this query is a Header (has Detail children) ─────────
                var detailIds = (await sqlConn.QueryAsync<int>(
                    PredefinedQuerySQLQuery.GetDetailIdsByHeaderId,
                    new { HeaderQueryId = id },
                    transaction
                )).ToList();

                bool isHeader = detailIds.Any();

                if (isHeader)
                {
                    
                    await ClearDetailQueriesAsync(sqlConn, transaction, id);
                }
                else
                {
               
                    var usages = await sqlConn.QueryAsync<ReferenceLinkDto>(
                        PredefinedQuerySQLQuery.GetDetailQueryExternalUsages,
                        new { DetailQueryId = id },
                        transaction
                    );

                    if (usages.Any())
                    {
                        throw new InvalidOperationException(
                            $"Detail Query with ID {id} cannot be deleted because it has external references."
                        );
                    }
                }

                await sqlConn.ExecuteAsync(
                    PredefinedQuerySQLQuery.DeleteHeaderAndDetailLinks,
                    new { Id = id },
                    transaction
                );

                int rows = await sqlConn.ExecuteAsync(
                    PredefinedQuerySQLQuery.Delete,
                    new { Id = id },
                    transaction
                );


                if (rows <= 0)
                    throw new KeyNotFoundException($"Predefined Query with ID {id} not found.");

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
        #endregion

        #region Execute Button Logic for Dynamic Query Based

        public async Task<IEnumerable<dynamic>> ExecuteQuery(string sql, DynamicParameters param)
        {
            using var connection = _context.CreateConnection();
            var sqlConn = (SqlConnection)connection;
            await sqlConn.OpenAsync();
            return await connection.QueryAsync(sql, param);
        }

        public async Task<(bool Success, string ErrorMessage)> ExecuteTestQuery(string query)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(query) ||
                    !query.Trim().StartsWith("SELECT", StringComparison.OrdinalIgnoreCase))
                {
                    return (false, "Only SELECT queries allowed.");
                }

                query = Regex.Replace(query, @"@(\w+)", "$1");

                using var connection = _context.CreateConnection();
                var sqlConn = (SqlConnection)connection;
                await sqlConn.OpenAsync();

                if (connection is SqlConnection sql)
                {
                    await sql.OpenAsync();
                    try
                    {
                        await sql.ExecuteAsync(query);
                        return (true, "");
                    }
                    catch (Exception ex)
                    {
                        return (false, $"SQL Error: {ex.Message}");
                    }
                }

                return (false, "Invalid SQL connection.");
            }
            catch (Exception ex)
            {
                return (false, $"Connection Error: {ex.Message}");
            }
        }

        public async Task<bool> ExecuteDynamicQuery<T>(string queryName, T parameters)
        {
            using var connection = _context.CreateConnection();
            var sqlConn = (SqlConnection)connection;
            await sqlConn.OpenAsync();

            var query = await connection.QuerySingleOrDefaultAsync<string>(
                PredefinedQuerySQLQuery.GetDynamicQueryByName,
                new { Name = queryName });

            if (string.IsNullOrWhiteSpace(query))
                return false;

            return await connection.ExecuteScalarAsync<bool>(query, new DynamicParameters(parameters));
        }

        #endregion

        #region Dynamic Query Validation Purpose

        public async Task<bool> ValidatePredefinedQuery(PredefinedQueryModel Model, IDbConnection connection)
        {
            // Validate QueryType exists
            var isValidType = await connection.ExecuteScalarAsync<bool>(
                PredefinedQuerySQLQuery.CheckQueryTypeExists,
                new { Id = Model.QueryTypeId }
            );

            if (!isValidType)
                throw new Exception($"Invalid QueryTypeId: {Model.QueryTypeId}");

            // SQL VALIDATION

            if (!string.IsNullOrWhiteSpace(Model.DynamicQuery))
            {
                var sqlConn = (SqlConnection)connection;
                if (sqlConn.State != ConnectionState.Open)
                    await sqlConn.OpenAsync();

                var parameters = Regex.Matches(Model.DynamicQuery, @"@\w+")
                                      .Select(m => m.Value)
                                      .Distinct()
                                      .ToList();

                string declareBlock = "";
                if (parameters.Any())
                    declareBlock = string.Join(";", parameters.Select(p => $"DECLARE {p} NVARCHAR(MAX)")) + ";";

                string validationSql = $@"
                    {declareBlock}
                    {Model.DynamicQuery}
                ";

                try
                {
                    await sqlConn.ExecuteAsync(validationSql);
                }
                catch (Exception ex)
                {
                    throw new Exception($"Query Failed: {ex.Message}");
                }
            }

            if ((QueryTypesEnum)Model.QueryTypeId == QueryTypesEnum.Matrix)
            {
                if (string.IsNullOrWhiteSpace(Model.DynamicQuery))
                    throw new Exception("Matrix query must include an aggregate function.");

                if (!Regex.IsMatch(Model.DynamicQuery,
                    @"\b(COUNT|SUM|AVG|MIN|MAX)\s*\(",
                    RegexOptions.IgnoreCase))
                    throw new Exception("Matrix query must include an aggregate function.");

                var matches = Regex.Matches(Model.DynamicQuery, @"@\w+")
                 .Select(x => x.Value.Trim().ToLower())
                    .ToList();

                var allowed = new[] { "@userid", "@roleid" };

                if (matches.Any(x => !allowed.Contains(x)))
                    throw new Exception("Matrix query allows only @UserId and @RoleId parameters.");

                var sqlConn = (SqlConnection)connection;
                if (sqlConn.State != ConnectionState.Open)
                    await sqlConn.OpenAsync();

                string declareBlock = "";
                if (matches.Any())
                    declareBlock = string.Join(";", matches.Select(p => $"DECLARE {p} NVARCHAR(MAX)")) + ";";

                string validationSql = $@"
                    {declareBlock}
                    {Model.DynamicQuery.Trim()}
                ";

                using var cmd = new SqlCommand(validationSql, sqlConn);
                using var reader = await cmd.ExecuteReaderAsync();

                var dt = new DataTable();
                dt.Load(reader);

                if (dt.Rows.Count != 1 || dt.Columns.Count != 1)
                    throw new Exception("Matrix query must return exactly 1 row and 1 column.");
            }

            return true;
        }

        public async Task<bool> RecalculateKpis(PredefinedQueryModel Model, IDbConnection connection)
        {
            using var transaction = connection.BeginTransaction();

            var kpiList = await connection.QueryAsync<KpiModel>(
                PredefinedQuerySQLQuery.GetKpisForQuery,
                new { Id = Model.ID },
                transaction);

            foreach (var dr in kpiList)
            {
                var parameters = new { _userInfo.UserId, _userInfo.RoleId };
                int result = 0;

                if (!string.IsNullOrWhiteSpace(Model.DynamicQuery))
                {
                    var normalized = Model.DynamicQuery.Trim();

                    if (Regex.IsMatch(normalized, @"select\s+(count|sum|avg|min|max)\s*\(", RegexOptions.IgnoreCase))
                    {
                        result = await connection.ExecuteScalarAsync<int>(normalized, parameters, transaction);
                    }
                    else
                    {
                        var temp = await connection.ExecuteScalarAsync<object>(normalized, parameters, transaction);
                        int.TryParse(temp?.ToString(), out result);
                    }
                }

                await connection.ExecuteAsync(
                    PredefinedQuerySQLQuery.UpdateKpi,
                    new { ActualValue = result, Id = dr.ID },
                    transaction);

                await connection.ExecuteAsync(
                    PredefinedQuerySQLQuery.InsertKpiMeasurement,
                    new { KpiId = dr.ID, ActualValue = result, CreatedBy = dr.CREATEDBY },
                    transaction);
            }

            transaction.Commit();
            return true;
        }

        #endregion
    
        #region Dynamic Predefined Query Execution

        private static readonly string _adminSchema = DatabaseSchema.Admin.ToString();

        public async Task<dynamic?> ExecuteQueryForSingleRecord(string queryName, long recordId)
        {
            using var connection = _context.CreateConnection();
            string fetchSql = $@"SELECT DynamicQuery FROM [{_adminSchema}].PredefinedQueries WHERE Name = @Name";
            var dynamicQuery = await connection.QuerySingleOrDefaultAsync<string>(fetchSql, new { Name = queryName });
            if (string.IsNullOrWhiteSpace(dynamicQuery) || recordId <= 0) return null;
            string filteredQuery = $@"SELECT * FROM ({dynamicQuery}) AS _pq WHERE _pq.ID = @RecordId";
            return await connection.QuerySingleOrDefaultAsync<dynamic>(filteredQuery, new { RecordId = recordId });
        }
      
        public async Task<IEnumerable<dynamic>> ExecuteQueryAllRecords(string queryName, long recordId = 0)
        {
            using var connection = _context.CreateConnection();
            string fetchSql = $@"SELECT DynamicQuery FROM [{_adminSchema}].PredefinedQueries WHERE Name = @Name";
            var dynamicQuery = await connection.QuerySingleOrDefaultAsync<string>(fetchSql, new { Name = queryName });
            if (string.IsNullOrWhiteSpace(dynamicQuery)) return Enumerable.Empty<dynamic>();
            
            string? paramName = ExtractFirstParamName(dynamicQuery);
            if (paramName != null)
            {
                var dynParams = new DynamicParameters();
                dynParams.Add(paramName, recordId);
                return await connection.QueryAsync<dynamic>(dynamicQuery, dynParams);
            }
            return await connection.QueryAsync<dynamic>(dynamicQuery);
        }

        public async Task<IEnumerable<dynamic>> ExecuteChildQueryRecords(string queryName, long parentRecordId)
        {
            using var connection = _context.CreateConnection();
            string fetchSql = $@"SELECT DynamicQuery FROM [{_adminSchema}].PredefinedQueries WHERE Name = @Name";
            var dynamicQuery = await connection.QuerySingleOrDefaultAsync<string>(fetchSql, new { Name = queryName });
            if (string.IsNullOrWhiteSpace(dynamicQuery)) return Enumerable.Empty<dynamic>();

            string? paramName = ExtractFirstParamName(dynamicQuery);
            if (paramName != null)
            {
                var dynParams = new DynamicParameters();
                dynParams.Add(paramName, parentRecordId);
                return await connection.QueryAsync<dynamic>(dynamicQuery, dynParams);
            }

            if (HasHardcodedWhereClause(dynamicQuery))
                return await connection.QueryAsync<dynamic>(dynamicQuery);

            var sampleRow = await connection
                .QueryFirstOrDefaultAsync<dynamic>(dynamicQuery)
                as IDictionary<string, object>;

            if (sampleRow == null) return Enumerable.Empty<dynamic>();

            var fkColumn = sampleRow.Keys.FirstOrDefault(k =>
                k.EndsWith("Id", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(k, "ID", StringComparison.OrdinalIgnoreCase));

            if (string.IsNullOrEmpty(fkColumn))
                return await connection.QueryAsync<dynamic>(dynamicQuery);

            string childQuery = $@"SELECT * FROM ({dynamicQuery}) AS _cq WHERE _cq.[{fkColumn}] = @ParentId";
            return await connection.QueryAsync<dynamic>(childQuery, new { ParentId = parentRecordId });
        }

        private static string? ExtractFirstParamName(string query)
        {
            var match = Regex.Match(query, @"@([A-Za-z_][A-Za-z0-9_]*)", RegexOptions.IgnoreCase);
            return match.Success ? match.Groups[1].Value : null;
        }

        private static bool HasHardcodedWhereClause(string query)
        {
            string normalized = Regex.Replace(query.Trim(), @"\s+", " ");
            bool hasWhere = Regex.IsMatch(normalized, @"FROM.+WHERE",
                RegexOptions.IgnoreCase | RegexOptions.Singleline);
            bool hasParam = Regex.IsMatch(normalized, @"@\w+", RegexOptions.IgnoreCase);
            return hasWhere && !hasParam;
        }

        #endregion
}
}
