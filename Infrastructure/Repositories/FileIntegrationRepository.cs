using Application.Modules.FileIntegration.Queries;
using Dapper;
using Entities.Enums;
using Entities.Models.FileIntegration;
using Entities.Models.Request;
using Entities.Models.Response;
using Interfaces;
using System.Data;
using DTOs.FileIntegrations;
using static DapperDB.DapperDbContext;
using Services;

namespace Repositories
{
    public class FileIntegrationRepository(DbContext _context) : IFileIntegration
    {
        #region GET

        public async Task<UpdateHeaderDTO?> GetHeaderConfigurationById(int id)
        {
            using var connection = _context.CreateConnection();
            var record = await connection.QueryFirstOrDefaultAsync<UpdateHeaderDTO>(
                FileIntegrationHeaderSQLQuery.GetHeaderConfigurationById,
                new { Id = id }
            );
            return record;
        }
        public async Task<Response> GetPagedListAsyncHeader(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["name"] = "f.Name"
            };
            string sql = GridQueryBuilder.BuildGetAllQuery(request, FileIntegrationHeaderSQLQuery.BaseQuery, FileIntegrationHeaderSQLQuery.CountQuery,fieldMappings:fieldMappings);
            using var connection = _context.CreateConnection();
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var data = await multi.ReadAsync<FileIntegrationHeaderGridDto>();
            var total = await multi.ReadSingleAsync<int>();
            return new Response(data.ToList(), [], total, false);
        }

        public async Task<List<FileIntegrationDetailModel>> GetAll()
        {
            using var connection = _context.CreateConnection();

            var result = await connection.QueryAsync<FileIntegrationDetailModel>(
                FileIntegrationHeaderSQLQuery.GetAllDetails
            );

            return [.. result];
        }

        public async Task<FileIntegrationDetailModel?> GetById(int id)
        {
            using var connection = _context.CreateConnection();

            return await connection.QueryFirstOrDefaultAsync<FileIntegrationDetailModel>(
                FileIntegrationHeaderSQLQuery.GetDetailById,
                new { Id = id }
            );
        }

        public async Task<IEnumerable<FileIntegrationHeaderModel>> GetAllHeaderConfigurations()
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<FileIntegrationHeaderModel>(FileIntegrationHeaderSQLQuery.GetAll);
        }


        public async Task<Response> GetPagedListAsyncDetail(Request request, int headerId)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["fileFieldName"] = "d.FileFieldName",
                ["fieldDefinationName"] = "f.Name",
                ["queryFieldName"] = "d.QueryFieldName"
            };
            using var connection = _context.CreateConnection();
            var param = new
            {
                HeaderId = headerId,
                skip = request.Skip,
                take = request.Take
            };
            string sql = GridQueryBuilder.BuildGetAllQuery(request,FileIntegrationHeaderSQLQuery.BaseQueryDetail,FileIntegrationHeaderSQLQuery.CountQueryDetail,orderBy:"d.ID",tableAlias: "d",fieldMappings:fieldMappings);
            using var multi = await connection.QueryMultipleAsync(sql, param);
            var data = await multi.ReadAsync<CreateDetailDTO>();
            var total = await multi.ReadSingleAsync<int>();
            return new Response(data.ToList(), [], total, false);
        }


        public async Task<List<Dictionary<string, object>>> GetDetailFileIntegrationUsage(int id)
        {
            using var connection = _context.CreateConnection();

            var result = await connection.QueryAsync(
                FileIntegrationHeaderSQLQuery.GetDetailFileIntegrationUsage,
                new { HeaderIntegrationId = id }
            );

            return [.. result
                .Select(row => ((IDictionary<string, object>)row)
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value))];
        }

        #endregion GET

        #region POST & PUT



        public async Task<int> AddDetailConfiguration(FileIntegrationDetailModel detailConfig)
        {
            //await ValidateDuplicateMapping(detailConfig, connection);

            using var connection = _context.CreateConnection();
            var newId = await connection.ExecuteScalarAsync<int>(FileIntegrationHeaderSQLQuery.InsertDetailConfiguration, detailConfig);
            return newId;
        }

        public async Task<int> UpdateDetailConfiguration(FileIntegrationDetailModel detailConfig)
        {
            //await ValidateDuplicateMapping(detailConfig);

            using var connection = _context.CreateConnection();
            var updatedId = await connection.ExecuteScalarAsync<int>(FileIntegrationHeaderSQLQuery.UpdateDetailConfiguration, detailConfig);
            return updatedId;
        }

        public async Task<int> SaveHeader(FileIntegrationHeaderModel config)
        {
            using var connection = _context.CreateConnection();

            return await connection.QuerySingleAsync<int>(
                FileIntegrationHeaderSQLQuery.CreateHeader,
                config
            );
        }

        public async Task<int> UpdateHeader(FileIntegrationHeaderModel config)
        {
            using var connection = _context.CreateConnection();


            var rows = await connection.ExecuteAsync(
                FileIntegrationHeaderSQLQuery.UpdateHeader,
                config
            );

            return rows > 0 ? config.ID : 0;
        }

        #endregion POST & PUT

        #region DELETE

        public async Task<bool> DeleteHeaderConfiguration(int id)
        {
            using var connection = _context.CreateConnection();

            var rows = await connection.ExecuteAsync(
                FileIntegrationHeaderSQLQuery.DeleteHeader,
                new { Id = id }
            );

            return rows > 0;
        }

        public async Task<bool> Delete(int id)
        {
            using var connection = _context.CreateConnection();

            var rows = await connection.ExecuteAsync(
                FileIntegrationHeaderSQLQuery.DeleteDetail,
                new { Id = id }
            );

            return rows > 0;
        }

        public async Task<bool> DeleteByHeaderId(int headerId)
        {
            using var connection = _context.CreateConnection();

            var rows = await connection.ExecuteAsync(
                FileIntegrationHeaderSQLQuery.DeleteByHeaderId,
                new { HeaderId = headerId }
            );

            return rows > 0;
        }

        #endregion DELETE

        #region VALIDATION

        public async Task<bool> ValidateDuplicateName(string? name, int id)
        {
            using var connection = _context.CreateConnection();
            var duplicateCount = await connection.ExecuteScalarAsync<int>(
                FileIntegrationHeaderSQLQuery.DuplicateNameCheck,
                new { Name = name, ID = id }
            );

            return duplicateCount > 0;
        }




        public async Task<int> ValidateDuplicateMapping(CreateDetailDTO detailConfig)
        {
            using var connection = _context.CreateConnection();

            var count = await connection.ExecuteScalarAsync<int>(
                FileIntegrationHeaderSQLQuery.DuplicateMappingCheck,
                detailConfig
            );

            return count;
        }

        #endregion VALIDATION
    }
}