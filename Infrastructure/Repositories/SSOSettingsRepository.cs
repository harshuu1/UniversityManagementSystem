using Application.Modules.SS.Queries;
using Application.Modules.SSOSettings.Queries;
using Dapper;
using DTOs.SSOConfiguration;
using DTOs.SSOSettings;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.SSOSettings;
using Interfaces;
using Services;
using static DapperDB.DapperDbContext;
namespace Repositories
{
    public class SSOSettingsRepository(DbContext context) : ISSOSettings
    {
        #region MEMBER VARIABLES

        private readonly DbContext _dbcontext = context;

        #endregion

        #region GET

        public async Task<SSOSettingsDto?> GetByIdSSOSettings(int id)
        {
            using var connection = _dbcontext.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<SSOSettingsDto>(
                SSOSettingsSQLQuery.GetById,
                new { Id=id }
            );
        }

        #endregion

        #region POST & PUT



        public async Task<IEnumerable<SSOSettingsModel>> GetAllSSOSettings()
        {
            using var connection = _dbcontext.CreateConnection();
            return await connection.QueryAsync<SSOSettingsModel>(SSOSettingsSQLQuery.GetAll);
        }

        public async Task<Response> GetSSOSettings(Request request)
        {
            string sql = GridQueryBuilder.BuildGetAllQuery(request, SSOSettingsSQLQuery.BaseQuery, SSOSettingsSQLQuery.CountQuery);
            using var connection = _dbcontext.CreateConnection();
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var data = await multi.ReadAsync<SSOSettingsDto>();
            var total = await multi.ReadSingleAsync<int>();
            return new Response(data.ToList(), [], total, false);
        }



        public async Task<int> CreateSSOSettings(SSOSettingsModel model)
        {
            using var connection = _dbcontext.CreateConnection();
            return await connection.ExecuteScalarAsync<int>(
                SSOSettingsSQLQuery.Create,
                model
            );
        }

        public async Task<bool> UpdateSSOSettings(SSOSettingsModel model)
        {
            using var connection = _dbcontext.CreateConnection();
            int rows = await connection.ExecuteAsync(
                SSOSettingsSQLQuery.Update,
                model
            );

            return rows > 0;
        }

        #endregion

      
    }

}
