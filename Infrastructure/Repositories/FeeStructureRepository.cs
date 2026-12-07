using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.FeeStructure;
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
using Application.Modules.FeeStructure.Queries;
using Entities.Models.Auth;

using DTOs.FeeStructure.List;
using Services.Helper;
namespace Repositories
{
    public class FeeStructureRepository(DbContext context, UserInfo userInfo) : IFeeStructure
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<FeeStructureModel?> GetFeeStructureById(Int32  feestructure)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<FeeStructureModel?>(FeeStructureSQLQuery.GetById, new { Id = feestructure });


                return result;
        }
        public async Task<List<FeeStructureModel>> GetAllFeeStructure()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<FeeStructureModel>(FeeStructureSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetFeeStructure(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "FeeStructure.Id",
                ["ProgramId_AcademicProgram"] = "AcademicProgram_alias1.ProgramName",
                ["AcademicSessionId_AcademicSession"] = "AcademicSession_alias2.SessionName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                FeeStructureSQLQuery.BaseQuery,
                FeeStructureSQLQuery.CountQuery,
                orderBy: "FeeStructure.Id",
                tableAlias: "FeeStructure",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<FeeStructureModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetFeeStructure_FeeStructureListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "FeeStructure.Id",
                ["ProgramId_AcademicProgram"] = "AcademicProgram_alias1.ProgramName",
                ["AcademicSessionId_AcademicSession"] = "AcademicSession_alias2.SessionName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                FeeStructureSQLQuery.BaseQuery_FeeStructureListProfile,
                FeeStructureSQLQuery.CountQuery_FeeStructureListProfile,
                orderBy: "FeeStructure.Id",
                tableAlias: "FeeStructure",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<FeeStructureListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateFeeStructure(FeeStructureModel feestructure)
        {
            feestructure.CREATEDBY = _userInfo.UserId;
            feestructure.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(FeeStructureSQLQuery.Create, feestructure);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create FeeStructure" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateFeeStructure(FeeStructureModel feestructure)
        {
            feestructure.MODIFIEDBY = _userInfo.UserId;
            feestructure.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(FeeStructureSQLQuery.Update, feestructure);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = feestructure.ID,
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

        public async Task<bool> DeleteFeeStructure(Int32 feestructure)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(FeeStructureSQLQuery.Delete, new { Id = feestructure });
            return rows > 0;
        }

        #endregion

        #region Post & Put for FeeStructureForm
        public async Task<CreationResponseModel<Int32>> CreateFeeStructureForm(FeeStructureModel feestructure)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(FeeStructureSQLQuery.CreateFeeStructureForm, feestructure);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateFeeStructureForm(FeeStructureModel feestructure)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(FeeStructureSQLQuery.UpdateFeeStructureForm, feestructure);
             return new CreationResponseModel<Int32>{Id=feestructure.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<FeeStructureReferenceResponse>> GetFeeStructureReferencesAsync(Int32 feestructureId)
        {
            var allResponses = new List<FeeStructureReferenceResponse>();

            return allResponses;
        }

        #endregion

    }
}
