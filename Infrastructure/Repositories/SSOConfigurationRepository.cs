
using Application.Modules.SS.Queries;
using Dapper;
using DapperDB;
using DTOs.SSOConfiguration;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.SSOConfiguration;
using Interfaces;
using Services;
using System.Collections.Generic;
using System.Threading.Tasks;
using static DapperDB.DapperDbContext;



namespace Repositories
{
    public class SSOConfigurationRepository(DbContext dbContext) : ISSOConfiguration
    {
        #region MEMBER VARIABLES

        private readonly DapperDbContext.DbContext _dbContext = dbContext;

        #endregion

        #region GET
        public async Task<List<Entities.Models.SSOSettings.SSOSettingsModel>> GetSSOSettingConfigurationAsync()
        {
            using var connection = _dbContext.CreateConnection();
            var result = await connection.QueryAsync<Entities.Models.SSOSettings.SSOSettingsModel>(SSOConfigurationSQLQuery.GetSSOSettingConfiguration);
            return result.ToList();
        }

        public async Task<List<SSOConfigurationModel>> GetAllSSOConfigurationAsync()
        {
            using var connection = _dbContext.CreateConnection();
            var result = await connection.QueryAsync<SSOConfigurationModel>(SSOConfigurationSQLQuery.GetSSOConfiguration);
            return result.ToList();
        }   

        public async Task<SSOConfigurationDto?> GetSSOConfigurationByIdAsync(int id)
        {
            using var connection = _dbContext.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<SSOConfigurationDto>(
                SSOConfigurationSQLQuery.GetSSOConfigurationById,
                new { Id = id }
            );
        }

        public async Task<Response> GetSSOConfigurationAsync(Request request)
        {
            string sql = GridQueryBuilder.BuildGetAllQuery(request, SSOConfigurationSQLQuery.BaseQuery, SSOConfigurationSQLQuery.CountQuery);
            using var connection = _dbContext.CreateConnection();
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var data = await multi.ReadAsync<SSOConfigurationDto>();
            var total = await multi.ReadSingleAsync<int>();
            return new Response(data.ToList(), [], total, false);
        }

        #endregion

        #region POST & PUT
        public async Task<int> CreateSSOConfigurationAsync(SSOConfigurationModel config)
        {

            using var connection = _dbContext.CreateConnection();
            return await connection.ExecuteScalarAsync<int>(SSOConfigurationSQLQuery.CreateSSOConfiguration, config);
        }

        public async Task<bool> UpdateSSOConfigurationAsync(SSOConfigurationModel config)
        {

            using var connection = _dbContext.CreateConnection();
            return await connection.ExecuteAsync(SSOConfigurationSQLQuery.UpdateSSOConfiguration, config) > 0;
        }

        #endregion

        #region DELETE
        public async Task<bool> DeleteSSOConfigurationAsync(int id)
        {


            using var connection = _dbContext.CreateConnection();
            return await connection.ExecuteAsync(SSOConfigurationSQLQuery.DeleteSSOConfiguration, new { Id = id }) > 0;
        }

        #endregion

    }
}
