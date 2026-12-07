using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.GradeScaleConfig;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Entities.Models.AppUser;
using Entities.Models.Request;
using Entities.Models.Response;
using static DapperDB.DapperDbContext;
using Interfaces;
using System.Text;
using Services;
using Application.Modules.GradeScaleConfig.Queries;
using Entities.Models.Auth;

using DTOs.GradeScaleConfig.List;
using Services.Helper;
namespace Repositories
{
    public class GradeScaleConfigRepository(DbContext context, UserInfo userInfo) : IGradeScaleConfig
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<GradeScaleConfigModel?> GetGradeScaleConfigById(Int32  gradescaleconfig)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<GradeScaleConfigModel?>(GradeScaleConfigSQLQuery.GetById, new { Id = gradescaleconfig });


                return result;
        }
        public async Task<List<GradeScaleConfigModel>> GetAllGradeScaleConfig()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<GradeScaleConfigModel>(GradeScaleConfigSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetGradeScaleConfig(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "GradeScaleConfig.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                GradeScaleConfigSQLQuery.BaseQuery,
                GradeScaleConfigSQLQuery.CountQuery,
                orderBy: "GradeScaleConfig.Id",
                tableAlias: "GradeScaleConfig",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<GradeScaleConfigModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetGradeScaleConfig_GradeScaleConfigListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "GradeScaleConfig.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                GradeScaleConfigSQLQuery.BaseQuery_GradeScaleConfigListProfile,
                GradeScaleConfigSQLQuery.CountQuery_GradeScaleConfigListProfile,
                orderBy: "GradeScaleConfig.Id",
                tableAlias: "GradeScaleConfig",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<GradeScaleConfigListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateGradeScaleConfig(GradeScaleConfigModel gradescaleconfig)
        {
            gradescaleconfig.CREATEDBY = _userInfo.UserId;
            gradescaleconfig.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(GradeScaleConfigSQLQuery.Create, gradescaleconfig);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create GradeScaleConfig" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateGradeScaleConfig(GradeScaleConfigModel gradescaleconfig)
        {
            gradescaleconfig.MODIFIEDBY = _userInfo.UserId;
            gradescaleconfig.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(GradeScaleConfigSQLQuery.Update, gradescaleconfig);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = gradescaleconfig.ID,
                    Message = "Updated and actions applied successfully"
                };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update the student. Please check if the ID is valid" };

            }
        }

        #endregion

        #region DELETE

        public async Task<bool> DeleteGradeScaleConfig(Int32 gradescaleconfig)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(GradeScaleConfigSQLQuery.Delete, new { Id = gradescaleconfig });
            return rows > 0;
        }

        #endregion

        #region Post & Put for GradeScaleConfigForm
        public async Task<CreationResponseModel<Int32>> CreateGradeScaleConfigForm(GradeScaleConfigModel gradescaleconfig)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(GradeScaleConfigSQLQuery.CreateGradeScaleConfigForm, gradescaleconfig);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateGradeScaleConfigForm(GradeScaleConfigModel gradescaleconfig)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(GradeScaleConfigSQLQuery.UpdateGradeScaleConfigForm, gradescaleconfig);
             return new CreationResponseModel<Int32>{Id=gradescaleconfig.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<GradeScaleConfigReferenceResponse>> GetGradeScaleConfigReferencesAsync(Int32 gradescaleconfigId)
        {
            var allResponses = new List<GradeScaleConfigReferenceResponse>();

            return allResponses;
        }

        #endregion

    }
}
