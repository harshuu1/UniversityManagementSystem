using Application.Modules.XMLIntegration.Queries;
using Dapper;
using DTOs.XmlIntegration;
using Entities.Models.Auth;
using Entities.Models.Response;
using Entities.Models.XmlIntegration;
using Interfaces;
using Services;
using System.Data;
using static Dapper.SqlMapper;
using static DapperDB.DapperDbContext;

namespace Repositories
{
    public class XmlIntegrationRepository(DbContext db, UserInfo userInfo) : IXmlIntegrationRepository
    {
        #region MEMBER VARIABLES

        private readonly DbContext _db = db;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region Validation
        public async Task<int> CheckDuplicateNameAsync(string name, int id = 0)
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteScalarAsync<int>(XmlIntegrationSQLQueries.CheckDuplicateName, new { Name = name, Id = id });
        }
        #endregion

        #region GET
        public async Task<IEnumerable<XmlIntegrationDto>> GetAllAsync()
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryAsync<XmlIntegrationDto>(XmlIntegrationSQLQueries.GetHeaders);
        }

        public async Task<Response> GetXMLIntegration(Entities.Models.Request.Request request)
        {
            string sql = GridQueryBuilder.BuildGetAllQuery(request, XmlIntegrationSQLQueries.BaseQuery, XmlIntegrationSQLQueries.CountQuery);
            using var conn = _db.CreateConnection();
            using var multi = await conn.QueryMultipleAsync(sql, request);
            var data = await multi.ReadAsync<XmlIntegrationGridDto>();
            var total = await multi.ReadSingleAsync<int>();
            return new Response(data.ToList(), [], total, false);
        }

        public async Task<List<XmlIntegrationDetailDTO>> GetAllDetails()
        {
            using var connection = _db.CreateConnection();
            var result = await connection.QueryAsync<XmlIntegrationDetailDTO>(XmlIntegrationSQLQueries.GetAllDetails);
            return result.ToList();
        }

        public async Task<Response> GetDetailConfigurations(Entities.Models.Request.Request request, int headerId)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["fileFieldName"] = "d.FileFieldName",
                ["fieldDefinationName"] = "f1.Name",
                ["detailEntity"] = "d.DetailEntity",
                ["DetailFieldName"] = "f.Name"
            };

            string sql = GridQueryBuilder.BuildGetAllQuery(request, XmlIntegrationSQLQueries.BaseQueryDetail, XmlIntegrationSQLQueries.CountQueryDetail, orderBy: "d.ID", tableAlias: "d", fieldMappings: fieldMappings);
            using var connection = _db.CreateConnection();
            var param = new { HeaderId = headerId, skip = request.Skip, take = request.Take };
            using var multi = await connection.QueryMultipleAsync(sql, param);
            var data = await multi.ReadAsync<XmlIntegrationDetailDTO>();
            var total = await multi.ReadSingleAsync<int>();
            return new Response(data.ToList(), [], total, false);
        }

        public async Task<XmlIntegrationDto> GetByIdAsync(int id)
        {
            using var connection = _db.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<XmlIntegrationDto>(XmlIntegrationSQLQueries.GetXmlIntegrationHeaderById, new { Id = id });
        }

        public async Task<List<XmlIntegrationDetailDTO>> GetXmlDetailById(int headerConfigurationId)
        {
            using var connection = _db.CreateConnection();
            var result = (await connection.QueryAsync<XmlIntegrationDetailDTO>(XmlIntegrationSQLQueries.GetByHeaderConfigurationID, new { HeaderConfigurationID = headerConfigurationId })).ToList();
            return result;
        }

        public async Task<XmlIntegrationDto> GetEntityByIdAsync(int headerId)
        {
            using var conn = _db.CreateConnection();
            var Entity = await conn.QueryFirstOrDefaultAsync<XmlIntegrationDto>(XmlIntegrationSQLQueries.GetHeaderEntityByHeaderId, new { HeaderId = headerId });
            return Entity;
        }

        public async Task<IEnumerable<DetailEntityDto>> GetDetailEntityByheaderId(int headerId)
        {
            using var conn = _db.CreateConnection();
            var entities = await conn.QueryAsync<DetailEntityDto>(XmlIntegrationSQLQueries.GetDetailEntityByHeaderId, new { HeaderId = headerId });
            return entities.ToList();
        }
        #endregion

        #region Create Operations
        public async Task<int> SaveHeader(XmlIntegration entity)
        {
          

            using var conn = _db.CreateConnection();
            return await conn.ExecuteScalarAsync<int>(XmlIntegrationSQLQueries.CreateHeader, entity);
        }

        public async Task<int> UpdateHeader(XmlIntegration entity)
        {
            using var conn = _db.CreateConnection();
            

            var rows = await conn.ExecuteAsync(XmlIntegrationSQLQueries.UpdateHeader, entity);
            return rows > 0 ? entity.Id : 0;
        }

        public async Task<int> SaveDetail(XmlIntegrationDetail detailConfig)
        {
            using var connection = _db.CreateConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                if (detailConfig.EntityId > 0 &&
                detailConfig.FieldDefinitionID == null &&
                detailConfig.DetailEntityId == null&&detailConfig.DetailEntity==null)
                {
                    await UpdateHeaderEntity(detailConfig, connection, transaction);
                    transaction.Commit();
                    return 1; 
                }
                else if (detailConfig.DetailEntityId != null)
                {
                    await UpdateHeaderEntity(detailConfig, connection, transaction);
                    var existingIds = await GetExistingDetailEntities(detailConfig, connection, transaction);
                    await DeleteRemovedEntities(detailConfig, existingIds, connection, transaction);
                    await InsertOrUpdateDetailEntities(detailConfig, connection, transaction);

                    transaction.Commit();
                    return 1;
                }
                await ProcessElseBlock(detailConfig, connection, transaction);

                transaction.Commit();
                return 1;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        private static async Task<bool> UpdateHeaderEntity(XmlIntegrationDetail detailConfig, IDbConnection connection, IDbTransaction transaction)
        {
            if (!detailConfig.EntityId.HasValue)
                return false;

            var rowsAffected = await connection.ExecuteAsync(XmlIntegrationSQLQueries.UpdateHeaderEntity, new { detailConfig.EntityId, detailConfig.HeaderConfigurationID }, transaction);
            return rowsAffected > 0;
        }

        private static async Task<List<int>> GetExistingDetailEntities(XmlIntegrationDetail detailConfig, IDbConnection connection, IDbTransaction transaction)
        {
            var existing = await connection.QueryAsync<int?>(XmlIntegrationSQLQueries.GetAllDetailEntity, new { detailConfig.HeaderConfigurationID }, transaction);
            return existing.Where(x => x.HasValue).Select(x => x.Value).ToList();
        }

        private static async Task DeleteRemovedEntities(XmlIntegrationDetail detailConfig, List<int> existingIds, IDbConnection connection, IDbTransaction transaction)
        {
            var newIds = detailConfig.DetailEntityId ?? new List<int>();
            var toDelete = existingIds.Except(newIds).ToList();

            if (!newIds.Any())
                toDelete = existingIds;

            if (!toDelete.Any())
                return;

            await connection.ExecuteAsync(
                XmlIntegrationSQLQueries.DeleteDetail,
                new { detailConfig.HeaderConfigurationID, ToDelete = toDelete },
                transaction);
        }

        private static async Task InsertOrUpdateDetailEntities(XmlIntegrationDetail detailConfig, IDbConnection connection, IDbTransaction transaction)
        {
            var detailIds = detailConfig.DetailEntityId ?? [];

            if (!detailIds.Any())
                return;

            foreach (var entityId in detailIds)
            {
                var existingId = await connection.ExecuteScalarAsync<int?>(
                    XmlIntegrationSQLQueries.GetIdByDetailEntity,
                    new { detailConfig.HeaderConfigurationID, DetailEntity = entityId },
                    transaction);

                if (existingId.HasValue)
                {
                    await connection.ExecuteAsync(
                        XmlIntegrationSQLQueries.UpdateModifiedInfo,
                        new { ID = existingId.Value, ModifiedBy = detailConfig.MODIFIEDBY },
                        transaction);
                }
                else
                {
                    await connection.ExecuteAsync(XmlIntegrationSQLQueries.InsertDetailEntity,
                        new
                        {
                            detailConfig.HeaderConfigurationID,
                            DetailEntity = entityId,
                            CreatedBy = detailConfig.CREATEDBY
                        },
                        transaction);
                }
            }
        }

        private static async Task ProcessElseBlock(XmlIntegrationDetail detailConfig, IDbConnection connection, IDbTransaction transaction)
        {
            var placeholderId = await connection.ExecuteScalarAsync<int?>(
                XmlIntegrationSQLQueries.GetplaceholderSql,
                detailConfig,
                transaction);
            var nullPlaceholder = await connection.ExecuteScalarAsync<int?>(
                XmlIntegrationSQLQueries.GetplaceholderSqlforheader,
                detailConfig,
                transaction);

            await CheckDuplicate(detailConfig, placeholderId, connection, transaction);
            bool isUpdated = false;
            if (placeholderId.HasValue)
            {
                await UpdateDetail(detailConfig, placeholderId.Value, connection, transaction);
                isUpdated = true;
            }
            else if (nullPlaceholder.HasValue)
            {
                await UpdateDetailNull(detailConfig, nullPlaceholder.Value, connection, transaction);
                isUpdated = true;
            }
            if (!isUpdated)
            {
                if(detailConfig.FieldDefinitionID!=null ||detailConfig.DetailEntityId!=null ||detailConfig.DetailFieldId!=null)
                await CreateDetail(detailConfig, connection, transaction);
            }
            await GetHeaderEntity(detailConfig, connection, transaction);
        }

        private static async Task CheckDuplicate(XmlIntegrationDetail detailConfig, int? existingId, IDbConnection connection, IDbTransaction transaction)
        {
            var duplicateCount = await connection.ExecuteScalarAsync<int>(
                XmlIntegrationSQLQueries.GetduplicateSql,
                new
                {
                    detailConfig.HeaderConfigurationID,
                    ID = existingId,
                    detailConfig.FileFieldName,
                    detailConfig.FieldDefinitionID,
                    detailConfig.DetailFieldId
                },
                transaction);

            if (duplicateCount > 0)
                throw new ApplicationException("Selected Control is already mapped with another record.");
        }

        private static async Task UpdateDetail(XmlIntegrationDetail detailConfig, int id, IDbConnection connection, IDbTransaction transaction)
        {
            await connection.ExecuteAsync(
                XmlIntegrationSQLQueries.UpdateDetail,
                new
                {
                    ID = id,
                    detailConfig.FileFieldName,
                    detailConfig.FieldDefinitionID,
                    detailConfig.DetailFieldId,
                    detailConfig.MODIFIEDBY
                },
                transaction);
        }

        private static async Task UpdateDetailNull(XmlIntegrationDetail detailConfig, int id, IDbConnection connection, IDbTransaction transaction)
        {
            await connection.ExecuteAsync(
                XmlIntegrationSQLQueries.UpdateDetailWithDetailFieldId,
                new
                {
                    ID = id,
                    detailConfig.FileFieldName,
                    detailConfig.FieldDefinitionID,
                    detailConfig.DetailFieldId,
                    ModifiedBy = detailConfig.MODIFIEDBY
                },
                transaction);
        }

        private static async Task CreateDetail(XmlIntegrationDetail detailConfig, IDbConnection connection, IDbTransaction transaction)
        {
            await connection.ExecuteAsync(
                XmlIntegrationSQLQueries.CreateDetail,
                detailConfig,
                transaction);
        }

        private static async Task<int?> GetHeaderEntity(XmlIntegrationDetail detailConfig, IDbConnection connection, IDbTransaction transaction)
        {
            return await connection.ExecuteScalarAsync<int?>(
                XmlIntegrationSQLQueries.GetHeaderEntity,
                new { detailConfig.HeaderConfigurationID },
                transaction);
        }
        #endregion

        #region Delete Operations
        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = _db.CreateConnection();
            await conn.ExecuteAsync(XmlIntegrationSQLQueries.DeleteDetailByID, new { Id = id });
            var rows = await conn.ExecuteAsync(XmlIntegrationSQLQueries.DeleteHeader, new { Id = id });
            return rows > 0;
        }

        public async Task<string> DeleteDetail(int id)
        {
            using var connection = _db.CreateConnection();
            var detailInfo = await GetDetailInfoAsync(id, connection);
            int recordCount = await GetRecordCountAsync(detailInfo, connection);
            return await DeleteRecordAsync(id, recordCount, connection);
        }

        private static async Task<(int HeaderConfigurationID, int? DetailEntity)> GetDetailInfoAsync(int id, IDbConnection connection)
        {
            return await connection.QueryFirstOrDefaultAsync<(int, int?)>(
                XmlIntegrationSQLQueries.GetHeaderConfigurationIDAndDetailEntity,
                new { Id = id }
            );
        }

        private static async Task<int> GetRecordCountAsync((int HeaderConfigurationID, int? DetailEntity) detailInfo, IDbConnection connection)
        {
            var headerId = detailInfo.HeaderConfigurationID;
            var detailEntity = detailInfo.DetailEntity;
            int recordCount = await connection.ExecuteScalarAsync<int>(
                XmlIntegrationSQLQueries.GetCountForHeaderDetailEntity, new { HeaderConfigurationID = headerId, DetailEntity = detailEntity });
            return recordCount;
        }

        private static async Task<string> DeleteRecordAsync(int id, int recordCount, IDbConnection connection)
        {
            if (recordCount == 1)
            {
                int affected = await connection.ExecuteAsync(XmlIntegrationSQLQueries.UpdateDetailForLastRecored, new { Id = id });
                return affected > 0 ? "Cleared" : "Failure";
            }
            else
            {
                int deleted = await connection.ExecuteAsync(XmlIntegrationSQLQueries.DeleteDetailById, new { Id = id });
                return deleted > 0 ? "Deleted" : "Failure";
            }
        }

        public async Task<int> DeleteDetailByHeaderConfiguration(int HeaderConfigurationID)
        {
            using var connection = _db.CreateConnection();
            var rows = await connection.ExecuteAsync(XmlIntegrationSQLQueries.DeleteDetailByHeaderConfigurationID, new { HeaderConfigurationID });
            return rows;
        }
        #endregion


        #region Field and Table Operations
        public async Task<IEnumerable<EntityDto>> GetEntity()
        {
            using var connection = _db.CreateConnection();
            var result = await connection.QueryAsync<EntityDto>(XmlIntegrationSQLQueries.GetEntityNameAndId);
            return result;
        }

        public async Task<IEnumerable<FieldDto>> GetFieldsByTableId(int tableId)
        {
            using var connection = _db.CreateConnection();
            var result = await connection.QueryAsync<FieldDto>(XmlIntegrationSQLQueries.GetFieldsByTableId, new { TableId = tableId });
            return result;
        }

        public async Task<IEnumerable<DetailTableDto>> GetDetailTable(int tableId)
        {
            using var connection = _db.CreateConnection();
            var result = await connection.QueryAsync<DetailTableDto>(XmlIntegrationSQLQueries.GetDetailTable, new { TableId = tableId });
            return result;
        }
        #endregion
    }
}