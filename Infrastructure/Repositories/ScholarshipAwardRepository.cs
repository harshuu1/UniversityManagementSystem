using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.ScholarshipAward;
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
using Application.Modules.ScholarshipAward.Queries;
using Entities.Models.Auth;

using DTOs.ScholarshipAward.List;
using Services.Helper;
namespace Repositories
{
    public class ScholarshipAwardRepository(DbContext context, UserInfo userInfo) : IScholarshipAward
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<ScholarshipAwardModel?> GetScholarshipAwardById(Int32  scholarshipaward)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<ScholarshipAwardModel?>(ScholarshipAwardSQLQuery.GetById, new { Id = scholarshipaward });


                return result;
        }
        public async Task<List<ScholarshipAwardModel>> GetAllScholarshipAward()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<ScholarshipAwardModel>(ScholarshipAwardSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetScholarshipAward(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ScholarshipAward.Id",
                ["StudentId_StudentProfile"] = "StudentProfile_alias1.FullName",
                ["SchemeId_ScholarshipScheme"] = "ScholarshipScheme_alias2.SchemeName",
                ["AcademicSessionId_AcademicSession"] = "AcademicSession_alias3.SessionName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ScholarshipAwardSQLQuery.BaseQuery,
                ScholarshipAwardSQLQuery.CountQuery,
                orderBy: "ScholarshipAward.Id",
                tableAlias: "ScholarshipAward",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<ScholarshipAwardModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetScholarshipAward_ScholarshipAwardListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ScholarshipAward.Id",
                ["StudentId_StudentProfile"] = "StudentProfile_alias1.FullName",
                ["SchemeId_ScholarshipScheme"] = "ScholarshipScheme_alias2.SchemeName",
                ["AcademicSessionId_AcademicSession"] = "AcademicSession_alias3.SessionName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ScholarshipAwardSQLQuery.BaseQuery_ScholarshipAwardListProfile,
                ScholarshipAwardSQLQuery.CountQuery_ScholarshipAwardListProfile,
                orderBy: "ScholarshipAward.Id",
                tableAlias: "ScholarshipAward",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<ScholarshipAwardListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateScholarshipAward(ScholarshipAwardModel scholarshipaward)
        {
            scholarshipaward.CREATEDBY = _userInfo.UserId;
            scholarshipaward.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(ScholarshipAwardSQLQuery.Create, scholarshipaward);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create ScholarshipAward" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateScholarshipAward(ScholarshipAwardModel scholarshipaward)
        {
            scholarshipaward.MODIFIEDBY = _userInfo.UserId;
            scholarshipaward.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(ScholarshipAwardSQLQuery.Update, scholarshipaward);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = scholarshipaward.ID,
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

        public async Task<bool> DeleteScholarshipAward(Int32 scholarshipaward)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(ScholarshipAwardSQLQuery.Delete, new { Id = scholarshipaward });
            return rows > 0;
        }

        #endregion

        #region Post & Put for ScholarshipAwardForm
        public async Task<CreationResponseModel<Int32>> CreateScholarshipAwardForm(ScholarshipAwardModel scholarshipaward)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(ScholarshipAwardSQLQuery.CreateScholarshipAwardForm, scholarshipaward);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateScholarshipAwardForm(ScholarshipAwardModel scholarshipaward)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(ScholarshipAwardSQLQuery.UpdateScholarshipAwardForm, scholarshipaward);
             return new CreationResponseModel<Int32>{Id=scholarshipaward.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<ScholarshipAwardReferenceResponse>> GetScholarshipAwardReferencesAsync(Int32 scholarshipawardId)
        {
            var allResponses = new List<ScholarshipAwardReferenceResponse>();

            return allResponses;
        }

        #endregion

    }
}
