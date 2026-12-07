using Application.Modules.AppSetting.Queries;
using Dapper;
using DTOs.AppSetting;
using Entities.Models.AppSetting;
using Entities.Models.Request;
using Entities.Models.Response;
using Interfaces;
using Services;
using static DapperDB.DapperDbContext;

namespace Repositories
{
    public class AppSettingRepository(DbContext context) : IAppSetting
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        #endregion

        #region GET 

        public async Task<AppSettingDTO?> GetById(int id)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<AppSettingDTO>(AppSettingSQLQuery.GetById, new { id });
        }
        public async Task<Response> GetPagedListAsync(Request request)
        {
            string sql = GridQueryBuilder.BuildGetAllQuery(request,AppSettingSQLQuery.BaseQuery,AppSettingSQLQuery.CountQuery);
            using var connection = _context.CreateConnection();
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var data = await multi.ReadAsync<GridAppsettingDTO>();
            var total = await multi.ReadSingleAsync<int>();
            return new Response(data.ToList(), [], total, false);
        }

        /// Determines whether a AppSetting with the given name already exists.
        public async Task<bool> IsAppSettingExistsAsync(string name, int id)
        {
            using var connection = _context.CreateConnection();

            int count = await connection.ExecuteScalarAsync<int>(AppSettingSQLQuery.CheckAppSettingExists,new { Name = name, Id = id });

            return count > 0;
        }

        #endregion

        #region POST & PUT
        public async Task<int> Create(AppSettingModel appSetting)
        {

            using var connection = _context.CreateConnection();
            return await connection.QuerySingleAsync<int>(AppSettingSQLQuery.Create, appSetting);
        }
        public async Task<bool> Update(AppSettingModel appSetting)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(AppSettingSQLQuery.Update, appSetting);
            return rows > 0;
        }
        #endregion

        #region DELETE

        public async Task<bool> Delete(int id)
        {
            using var connection = _context.CreateConnection();
            int res = await connection.ExecuteAsync(AppSettingSQLQuery.Delete, new { id });
            return res > 0;
        }

        #endregion

    }
}