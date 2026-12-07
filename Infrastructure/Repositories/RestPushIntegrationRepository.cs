using Application.Modules.RestPushIntegration.Queries;
using Dapper;
using DTOs.RestPushIntegration;
using Entities.Models.Auth;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.RestPushIntegration;
using Interfaces;
using Services;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using static DapperDB.DapperDbContext;

namespace Repositories
{
    public class RestPushIntegrationRepository(DbContext context, UserInfo userInfo) : IRestPushIntegration
    {

        #region MEMBER VARIABLES
        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;
        #endregion

        #region HeaderConfiguration

        public async Task<Response> GetPagedListAsync(Request request)
        {
            string sql = GridQueryBuilder.BuildGetAllQuery(request, RestPushIntegrationSQLQuery.BaseQuery, RestPushIntegrationSQLQuery.CountQuery);
            using var connection = _context.CreateConnection();
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var data = await multi.ReadAsync<RestPushIntegrationGridDto>();
            var total = await multi.ReadSingleAsync<int>();
            return new Response(data.ToList(), [], total, false);
        }

        public async Task<RestPushIntegrationDTO?> GetIntegrationById(int id)
        {
            using var connection = _context.CreateConnection();

            var result = await connection.QueryFirstOrDefaultAsync<RestPushIntegrationDTO>(
                RestPushIntegrationSQLQuery.GetIntegrationById,
                new { Id = id }
            );
            //if (result == null)
            //    return null;

            //if (!string.IsNullOrEmpty(result.KeyValueOfPassword))
            //    result.KeyValueOfPassword =
            //        EncryptionHelper.Decrypt(result.KeyValueOfPassword);

            //if (!string.IsNullOrEmpty(result.BasicAuthPassword))
            //    result.BasicAuthPassword =
            //        EncryptionHelper.Decrypt(result.BasicAuthPassword);

            return result;
        }

        public async Task<int> CreateIntegration(RestPushIntegrationFrameworkHeaderModel integration)
        {
            integration.CREATEDBY = _userInfo.UserId;
            integration.CREATEDDATE = DateTime.UtcNow;

            //integration.BasicAuthPassword = EncryptionHelper.Encrypt(integration.BasicAuthPassword!);
            //integration.KeyValueOfPassword = EncryptionHelper.Encrypt(integration.KeyValueOfPassword!);

            using var connection = _context.CreateConnection();

            return await connection.QuerySingleAsync<int>(RestPushIntegrationSQLQuery.CreateIntegration, integration);
        }

        public async Task<int> UpdateIntegration(RestPushIntegrationFrameworkHeaderModel integration)
        {
            if (integration.ID == 0)
                throw new ArgumentOutOfRangeException(nameof(integration.ID), "Integration ID is required for update.");


            using var connection = _context.CreateConnection();
            connection.Open();

            // Encrypt passwords
            //integration.BasicAuthPassword = EncryptionHelper.Encrypt(integration.BasicAuthPassword!);
            //integration.KeyValueOfPassword = EncryptionHelper.Encrypt(integration.KeyValueOfPassword!);

            integration.MODIFIEDBY = _userInfo.UserId;
            integration.MODIFIEDDATE = DateTime.UtcNow;

            int affectedRows = await connection.ExecuteAsync(RestPushIntegrationSQLQuery.UpdateIntegration, integration);

            return affectedRows;
        }

        public async Task<bool> DeleteIntegration(int id)
        {
            using var connection = _context.CreateConnection();
            int res = await connection.ExecuteAsync(RestPushIntegrationSQLQuery.DeleteIntegration, new { id });
            return res > 0;
        }

        #endregion

        #region new requestparameter

        public async Task<List<RequestParameterDTO>> GetRequestParametersByHeaderId(int headerId)
        {
            using var connection = _context.CreateConnection();

            var result = await connection.QueryAsync<RequestParameterDTO>(
                RestPushIntegrationSQLQuery.GetRequestParametersByHeaderId,
                new { HeaderID = headerId }
            );

            return result.ToList();
        }

        public async Task<int> SaveRequestParameter(RESTPushIntegrationRequestParametersModel parameter)
        {
            using var connection = _context.CreateConnection();

            if (parameter.ID > 0) // Update existing parameter
            {
                await connection.ExecuteAsync(
                    RestPushIntegrationSQLQuery.UpdateRequestParameter,
                    parameter
                );

                return parameter.ID;
            }

            var newId = await connection.QuerySingleAsync<int>(
                RestPushIntegrationSQLQuery.CreateRequestParameter,
                parameter
            );

            parameter.ID = newId;

            return newId;
        }

        public async Task<bool> DeleteRequestParameter(int id)
        {
            using var connection = _context.CreateConnection();
            int res = await connection.ExecuteAsync(RestPushIntegrationSQLQuery.DeleteRequestParameter, new { id });
            return res > 0;
        }

        #endregion

        #region DetailConfiguration 

        public async Task<Response> GetPagedListAsyncDetail(Request request, int? headerId, int? detailEntityId, int? detailQueryId)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["HeaderFieldName"] = "f1.Name",
                ["DetailFieldName"] = "f2.Name",
                ["QueryName"] = "p1.Name",
                ["EntityName"] = "t.Name",
                ["RequestParam"] = "d.RequestParam",
                ["QueryFieldName"] = "d.QueryFieldName",
                ["DetailQueryFieldName"] = "d.DetailQueryFieldName"
            };

            if (detailQueryId.HasValue && detailQueryId.Value > 0)
            {
                fieldMappings["DetailFieldName"] = "d.DetailQueryFieldName";
            }

            using var connection = _context.CreateConnection();

            string additionalWhere = "";

            if (detailQueryId.HasValue && detailQueryId.Value > 0)
            {
                additionalWhere = @"
                AND d.DetailQueryID = @DetailQueryId
                AND d.DetailQueryFieldName IS NOT NULL";
            }

            else if (detailEntityId.HasValue && detailEntityId.Value > 0)
            {
                additionalWhere = @"
                AND d.DetailEntityId = @DetailEntityId
                AND d.DetailFieldID IS NOT NULL";
            }

            else
            {
                additionalWhere = @"
                AND (d.DetailEntityId IS NULL OR d.DetailEntityId = 0)
                AND d.DetailQueryID IS NULL
                AND (
                    d.HeaderFieldID IS NOT NULL
                    OR d.QueryFieldName IS NOT NULL
                )";
            }

            var param = new
            {
                HeaderId = headerId,
                DetailEntityId = detailEntityId,
                DetailQueryId = detailQueryId,
                skip = request.Skip,
                take = request.Take
            };

            string baseQuery =
                RestPushIntegrationSQLQuery.BaseQueryDetail + additionalWhere;

            string countQuery =
                RestPushIntegrationSQLQuery.CountQueryDetail + additionalWhere;

            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                baseQuery,
                countQuery,
                orderBy: "d.ID",
                tableAlias: "d",
                fieldMappings: fieldMappings
            );

            using var multi = await connection.QueryMultipleAsync(sql, param);
            var data = await multi.ReadAsync<RestPushIntegrationDetailDTO>();
            var total = await multi.ReadSingleAsync<int>();

            return new Response(data.ToList(), [], total, false);
        }
        public async Task<int> SaveDetailConfiguration(RestPushIntegrationFrameworkDetailModel model)
        {
            if (model == null)
                throw new ValidationException("Detail data is required.");

            using var connection = _context.CreateConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {

                // UPDATE HEADER
                if (model.Entity.HasValue || model.QueryID.HasValue || !string.IsNullOrEmpty(model.FilterQuery))
                {
                    await UpdateHeader(model, connection, transaction);
                }

                int result = 0;

                // DETAIL ENTITY COLLECTION 
                if (model.DetailEntityCollection != null)
                {
                    var existingDetailIds = await GetExistingDetailIds(connection, transaction, model.HeaderID);

                    var toDelete = GetDetailEntitiesToDelete(existingDetailIds, model.DetailEntityCollection);

                    await DeleteDetailEntities(connection, transaction, model.HeaderID, toDelete);

                    var toInsert = model.DetailEntityCollection.Except(existingDetailIds).ToList();

                    await InsertDetailEntities(model, connection, transaction, toInsert);

                    await UpdateDetailEntities(model, connection, transaction, model.DetailEntityCollection);

                    result = model.DetailEntityCollection.Count;
                }
                // DETAIL QUERY COLLECTION
                if (model.DetailQueryCollection != null)
                {
                    var existingQueryIds = await GetExistingDetailQueryIds(
                        connection, transaction, model.HeaderID);

                    var toDeleteQueries = GetDetailQueriesToDelete(
                        existingQueryIds, model.DetailQueryCollection);

                    await DeleteDetailQueries(
                        connection, transaction, model.HeaderID, toDeleteQueries);

                    var toInsertQueries = model.DetailQueryCollection
                        .Except(existingQueryIds)
                        .ToList();

                    await InsertDetailQueries(
                        model, connection, transaction, toInsertQueries);

                    result += model.DetailQueryCollection.Count;
                }

                //  CONTROL MAPPING 
                else
                {
                    int? existingId = await getExistingId(model, connection, transaction);

                    var duplicateParams = new
                    {
                        model.HeaderID,
                        ID = existingId,
                        model.RequestParam,
                        model.HeaderFieldID,
                        model.DetailFieldID,
                        model.QueryFieldName,
                        model.DetailQueryFieldName
                    };

                    int count = await CheckDuplicateMapping(connection, transaction, duplicateParams);

                    if (count > 0)
                        throw new InvalidOperationException("Selected field is already mapped with another field");


                    if (existingId.HasValue)
                    {
                        await UpdateControlMapping(model, connection, transaction, existingId);
                    }
                    else
                        await InsertControlMapping(model, connection, transaction);

                    result = 1;
                }

                transaction.Commit();
                return result;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        private static async Task UpdateHeader(RestPushIntegrationFrameworkDetailModel model, IDbConnection connection, IDbTransaction transaction)
        {
            await connection.ExecuteAsync(RestPushIntegrationSQLQuery.UpdateHeader,
                                     new
                                     {
                                         Entity = model.Entity ?? (object)DBNull.Value,
                                         QueryID = model.QueryID ?? (object)DBNull.Value,
                                         FilterQuery = model.FilterQuery ?? (object)DBNull.Value,
                                         model.HeaderID,
                                         model.MODIFIEDBY,
                                         model.MODIFIEDDATE
                                     },
                                     transaction);
        }

        private async Task<List<int>> GetExistingDetailIds(IDbConnection connection, IDbTransaction transaction, int headerId)
        {
            return (await connection.QueryAsync<int?>(
                    RestPushIntegrationSQLQuery.ExistingDetailIds,
                    new { HeaderID = headerId },
                    transaction))
                .Where(x => x.HasValue)
                .Select(x => x!.Value)
                .ToList();
        }

        private List<int> GetDetailEntitiesToDelete(List<int> existingDetailIds, IEnumerable<int> detailEntityCollection)
        {
            if (detailEntityCollection == null || !detailEntityCollection.Any())
                return existingDetailIds;

            return existingDetailIds
                .Except(detailEntityCollection)
                .ToList();
        }

        private async Task DeleteDetailEntities(IDbConnection connection, IDbTransaction transaction, int headerId, List<int> detailEntityIdsToDelete)
        {
            if (detailEntityIdsToDelete == null || !detailEntityIdsToDelete.Any())
                return;

            await connection.ExecuteAsync(
                RestPushIntegrationSQLQuery.DeleteDetailEntities,
                new
                {
                    HeaderID = headerId,
                    ToDelete = detailEntityIdsToDelete
                },
                transaction);
        }
        private async Task InsertDetailEntities(RestPushIntegrationFrameworkDetailModel model, IDbConnection connection, IDbTransaction transaction, IEnumerable<int> detailEntityIds)
        {
            if (detailEntityIds == null || !detailEntityIds.Any())
                return;

            foreach (var detailId in detailEntityIds)
            {
                await connection.ExecuteAsync(
                    RestPushIntegrationSQLQuery.InsertDetailRecord,
                    new
                    {
                        HeaderID = model.HeaderID,
                        DetailEntityId = detailId,
                        CreatedBy = model.CREATEDBY,
                        CreatedDate = model.CREATEDBY
                    },
                    transaction);
            }
        }

        private async Task UpdateDetailEntities(RestPushIntegrationFrameworkDetailModel model, IDbConnection connection, IDbTransaction transaction, IEnumerable<int> detailEntityCollection)
        {
            if (detailEntityCollection == null || !detailEntityCollection.Any())
                return;

            await connection.ExecuteAsync(
                RestPushIntegrationSQLQuery.UpdateDetailRecord,
                new
                {
                    HeaderID = model.HeaderID,
                    DetailEntityCollection = detailEntityCollection,
                    ModifiedBy = model.MODIFIEDBY,
                    ModifiedDate = model.MODIFIEDDATE
                },
                transaction);
        }

        private static async Task<int?> getExistingId(RestPushIntegrationFrameworkDetailModel model, IDbConnection connection, IDbTransaction transaction)
        {
            return await connection.ExecuteScalarAsync<int?>(
                                    RestPushIntegrationSQLQuery.GetPlaceholderRecord,
                                    new
                                    {
                                        model.HeaderID,
                                        DetailEntityId = model.DetailEntityId ?? (object)DBNull.Value,
                                        DetailQueryID = model.DetailQueryID ?? (object)DBNull.Value
                                    },
                                    transaction);
        }
        private static async Task<int> CheckDuplicateMapping(IDbConnection connection, IDbTransaction transaction, object duplicateParams)
        {
            return await connection.ExecuteScalarAsync<int>(
                RestPushIntegrationSQLQuery.DuplicateMappingCheck,
                duplicateParams,
                transaction);
        }

        private static async Task InsertControlMapping(RestPushIntegrationFrameworkDetailModel model, IDbConnection connection, IDbTransaction transaction)
        {
            await connection.ExecuteAsync(
                RestPushIntegrationSQLQuery.InsertControlMapping,
                new
                {
                    model.HeaderID,
                    model.HeaderFieldID,
                    DetailEntityId = model.DetailEntityId ?? (object)DBNull.Value,
                    model.RequestParam,
                    model.DetailFieldID,
                    model.DetailObjectName,
                    model.QueryFieldName,
                    DetailQueryID = model.DetailQueryID ?? (object)DBNull.Value,
                    model.DetailQueryFieldName,
                    model.CREATEDBY,
                    model.CREATEDDATE
                },
                transaction);
        }

        private static async Task UpdateControlMapping(RestPushIntegrationFrameworkDetailModel model, IDbConnection connection, IDbTransaction transaction, int? existingId)
        {
            await connection.ExecuteAsync(
                RestPushIntegrationSQLQuery.UpdateControlMapping,
                new
                {
                    ID = existingId!.Value,
                    model.RequestParam,
                    model.HeaderFieldID,
                    model.DetailQueryID,
                    model.DetailQueryFieldName,
                    model.DetailFieldID,
                    model.DetailObjectName,
                    model.QueryFieldName,
                    model.MODIFIEDBY,
                    model.MODIFIEDDATE
                },
                transaction);
        }

        private async Task<List<int>> GetExistingDetailQueryIds(IDbConnection connection, IDbTransaction transaction, int headerId)
        {
            return (await connection.QueryAsync<int?>(
                RestPushIntegrationSQLQuery.ExistingDetailQueryIds, new { HeaderID = headerId }, transaction))
                .Where(x => x.HasValue)
                .Select(x => x!.Value)
                .ToList();
        }
        private List<int> GetDetailQueriesToDelete(List<int> existingQueryIds, IEnumerable<int> newQueryIds)
        {
            if (newQueryIds == null || !newQueryIds.Any())
                return existingQueryIds;

            return existingQueryIds
                .Except(newQueryIds)
                .ToList();
        }
        private async Task DeleteDetailQueries(IDbConnection connection, IDbTransaction transaction, int headerId, List<int> queryIdsToDelete)
        {
            if (queryIdsToDelete == null || !queryIdsToDelete.Any())
                return;

            await connection.ExecuteAsync(
                RestPushIntegrationSQLQuery.DeleteDetailQueries,
                new
                {
                    HeaderID = headerId,
                    ToDelete = queryIdsToDelete
                },
                transaction);
        }

        private async Task InsertDetailQueries(RestPushIntegrationFrameworkDetailModel model, IDbConnection connection, IDbTransaction transaction,
        IEnumerable<int> queryIds)
        {
            if (queryIds == null || !queryIds.Any())
                return;

            foreach (var queryId in queryIds)
            {
                await connection.ExecuteAsync(
                    RestPushIntegrationSQLQuery.InsertDetailQuery,
                    new
                    {
                        HeaderID = model.HeaderID,
                        DetailQueryID = queryId,
                        CreatedBy = model.CREATEDBY,
                        CreatedDate = model.CREATEDDATE
                    },
                    transaction);
            }
        }


        public async Task<bool> DeleteDetailConfiguration(int id)
        {
            using var connection = _context.CreateConnection();

            // get HeaderID and DetailEntityId
            (int HeaderID, int? DetailEntityId, int? DetailQueryId) detailInfo = await GetDetailConfigInfo(id, connection);

            var headerId = detailInfo.HeaderID;
            var detailTableId = detailInfo.DetailEntityId;
            var detailQueryId = detailInfo.DetailQueryId;

            int recordCount = await CountDetailEntityID(connection, headerId, detailTableId, detailQueryId);

            // If only one record then clear instead of delete
            return recordCount == 1
            ? await ClearDetailConfigurationInternal(connection, id)
            : await RemoveDetailConfigurationInternal(connection, id);
        }

        private static async Task<bool> ClearDetailConfigurationInternal(IDbConnection connection, int id)
        {
            int affected = await connection.ExecuteAsync(
                RestPushIntegrationSQLQuery.ClearDetailConfiguration,
                new { Id = id }
            );

            return affected > 0;
        }

        private static async Task<bool> RemoveDetailConfigurationInternal(IDbConnection connection, int id)
        {
            int affected = await connection.ExecuteAsync(
                RestPushIntegrationSQLQuery.DeleteDetailConfiguration,
                new { Id = id }
            );

            return affected > 0;
        }

        private static async Task<(int HeaderID, int? DetailEntityId, int? DetailQueryId)> GetDetailConfigInfo(int id, IDbConnection connection)
        {
            return await connection.QueryFirstOrDefaultAsync<(int HeaderID, int? DetailEntityId, int? DetailQueryId)>(
                RestPushIntegrationSQLQuery.GetDetailInfo,
                new { Id = id }
            );
        }
        private static async Task<int> CountDetailEntityID(IDbConnection connection, int headerId, int? detailTableId, int? detailQueryId)
        {
            // count total records for same HeaderID and DetailEntityId
            return await connection.ExecuteScalarAsync<int>(
                RestPushIntegrationSQLQuery.CountDetailRecords,
                new { HeaderID = headerId, DetailEntityId = detailTableId, DetailQueryId = detailQueryId }
            );
        }


        public async Task<bool> DeleteDetailConfigurationByHeaderId(int headerId)
        {
            using var connection = _context.CreateConnection();
            int res = await connection.ExecuteAsync(RestPushIntegrationSQLQuery.DeleteDetailConfigurationByHeaderId, new { headerId });
            return res > 0;
        }

        #endregion

        #region Method for Encrypt/Decrypt Password 
        public static class EncryptionHelper
        {
            private static readonly string EncryptionKey = "YourStrongSecretKey123!"; // move to config/secret
            private static readonly byte[] Salt = Encoding.UTF8.GetBytes("SomeSaltValue");

            public static string Encrypt(string plainText)
            {
                if (string.IsNullOrEmpty(plainText)) return plainText;

                using var aes = Aes.Create();
                var key = new Rfc2898DeriveBytes(
                password: EncryptionKey,
                salt: Salt,
                iterations: 100000, // recommended: at least 100,000
                hashAlgorithm: HashAlgorithmName.SHA256);

                aes.Key = key.GetBytes(32);
                aes.IV = key.GetBytes(16);

                using var ms = new MemoryStream();
                using (var cryptoStream = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
                using (var writer = new StreamWriter(cryptoStream))
                {
                    writer.Write(plainText);
                }

                return Convert.ToBase64String(ms.ToArray());
            }

            public static string Decrypt(string cipherText)
            {
                if (string.IsNullOrEmpty(cipherText)) return cipherText;

                using var aes = Aes.Create();
                var key = new Rfc2898DeriveBytes(
                password: EncryptionKey,
                salt: Salt,
                iterations: 100000, // recommended: at least 100,000
                hashAlgorithm: HashAlgorithmName.SHA256);

                aes.Key = key.GetBytes(32);
                aes.IV = key.GetBytes(16);

                using var ms = new MemoryStream(Convert.FromBase64String(cipherText));
                using var cryptoStream = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read);
                using var reader = new StreamReader(cryptoStream);

                return reader.ReadToEnd();
            }
        }
        #endregion

        #region Entity and Predefined Query Related Method

        public async Task<GetTableIdFromHeaderDTO?> GetTableIdFromHeader(int Id)
        {
            using var connection = _context.CreateConnection();

            var result = await connection.QueryFirstOrDefaultAsync<GetTableIdFromHeaderDTO>(
                RestPushIntegrationSQLQuery.GetTableIdFromHeader,
                new { Id });

            return result;
        }

        public async Task<List<GetFieldsByTableIdDTO>> GetFieldsByTableId(int tableId)
        {
            using var connection = _context.CreateConnection();
            var result = await connection.QueryAsync<GetFieldsByTableIdDTO>(RestPushIntegrationSQLQuery.GetFieldsByTableId, new { TableId = tableId });
            return result.ToList();
        }
        public async Task<Dictionary<string, int>> GetFieldTypeMapByQuery(int queryId)
        {
            using var connection = _context.CreateConnection();
            var result = await connection.QueryAsync<(string Name, int TypeId)>(RestPushIntegrationSQLQuery.GetFieldTypeMapByQuery);

            var restrictedTypeIds = new HashSet<int> { 21, 22, 25, 27, 28 };
            return result
                .GroupBy(x => x.Name.ToLower())
                .ToDictionary(
                    g => g.Key, g =>
                    {
                        var allowed = g.FirstOrDefault(x => !restrictedTypeIds.Contains(x.TypeId));
                        if (allowed != default)
                            return allowed.TypeId;                       
                        return g.First().TypeId;
                    }
                );
        }
        public async Task<string?> GetJsonKeysByHeadreIdAsync(int headerId)
        {
            using var connection = _context.CreateConnection();

            return await connection.QueryFirstOrDefaultAsync<string>(
                RestPushIntegrationSQLQuery.GetJsonKeysByHeadreId,
                new { Id = headerId });
        }

        public async Task<DataTable?> GetFieldsFromQuery(string query)
        {
            using (var connection = _context.CreateConnection())
            {
                var reader = await connection.ExecuteReaderAsync(query, CommandBehavior.SchemaOnly);
                return reader.GetSchemaTable();

            }
        }

        public async Task<string?> CheckDynamicQuery(int queryId)
        {
            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryFirstOrDefaultAsync<string>(RestPushIntegrationSQLQuery.GetDynamicQuery, new { Id = queryId });
            }
        }

        public async Task<List<PredefinedQueryDto>> GetByQueryTypeName()
        {
            using (var connection = _context.CreateConnection())
            {
                var result = await connection.QueryAsync<PredefinedQueryDto>(
                    RestPushIntegrationSQLQuery.GetByQueryTypeName,
                    new { QueryTypeName = "Reports" }
                );
                return result.ToList();
            }
        }

        public async Task<List<GetDetailTableDTO>> GetDetailTable(int tableId)
        {
            using var connection = _context.CreateConnection();

            var result = await connection.QueryAsync<GetDetailTableDTO>(
                RestPushIntegrationSQLQuery.GetDetailTableTableId,
                new { TableId = tableId }
            );

            return result.ToList();
        }

        public async Task<bool> HasDetailRecords(int headerId)
        {
            using var connection = _context.CreateConnection();
            var count = await connection.ExecuteScalarAsync<int>(RestPushIntegrationSQLQuery.HasDetailRecordsByHeaderId, new { HeaderID = headerId });
            return count > 0;
        }

        public async Task<bool> IsDuplicateIntegrationName(string name, int? id)
        {
            using var connection = _context.CreateConnection();
            var count = await connection.ExecuteScalarAsync<int>(RestPushIntegrationSQLQuery.CheckDuplicate, new { Name = name, Id = id });
            return count > 0;
        }

        public async Task<IEnumerable<GetAllDetailQueryDto>> GetAllDetailQuery(int queryId)
        {
            using var connection = _context.CreateConnection();
            var result = await connection.QueryAsync<GetAllDetailQueryDto>(
                RestPushIntegrationSQLQuery.GetDetailQueryByParentID,
                new { QueryID = queryId }
            );
            return result;
        }

        public async Task<IEnumerable<RestPushIntegrationDetailDTO?>> GetDetailByHeaderId(int headerId)
        {
            using var connection = _context.CreateConnection();

            return await connection.QueryAsync<RestPushIntegrationDetailDTO>(RestPushIntegrationSQLQuery.GetDetailByHeaderId, new { HeaderID = headerId });
        }

        public async Task<IEnumerable<RestPushIntegrationDetailDTO?>> GetHeaderWithDetailsByHeaderId(int headerId)
        {
            using var connection = _context.CreateConnection();

            return await connection.QueryAsync<RestPushIntegrationDetailDTO>(RestPushIntegrationSQLQuery.GetHeaderWithDetailsByHeaderId, new { HeaderID = headerId });
        }

        public async Task<bool> DeleteHeaderDetailConfigurationByHeaderId(int headerId)
        {
            using var connection = _context.CreateConnection();
            int res = await connection.ExecuteAsync(RestPushIntegrationSQLQuery.DeleteHeaderDetailConfigurationByHeaderId, new { headerId });
            return res > 0;
        }
        #endregion

        #region Task Status

        public async Task<Response> GetTaskStatusbyIntegrationIdList(Request request,int integrationId,int integrationType)
        
        {
            var parameters = new
            {
                request.Skip,
                request.Take,
                request.Sort,
                request.Filter,
                IntegrationId = integrationId,
                IntegrationType = integrationType
            };

            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                RestPushIntegrationSQLQuery.TaskStatusBaseQuery,
                RestPushIntegrationSQLQuery.TaskStatusCountQuery
            );

            using var connection = _context.CreateConnection();
            using var multi = await connection.QueryMultipleAsync(sql, parameters);

            var data = (await multi.ReadAsync<TaskStatusModel>()).ToList();
            var total = await multi.ReadSingleAsync<int>();

            return new Response(data, [], total, false);
        }

        #endregion
    }
}
