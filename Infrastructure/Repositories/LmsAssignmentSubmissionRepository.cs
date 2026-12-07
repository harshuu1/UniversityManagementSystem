using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.LmsAssignmentSubmission;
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
using Application.Modules.LmsAssignmentSubmission.Queries;
using Entities.Models.Auth;

using DTOs.LmsAssignmentSubmission.List;
using Services.Helper;
namespace Repositories
{
    public class LmsAssignmentSubmissionRepository(DbContext context, UserInfo userInfo) : ILmsAssignmentSubmission
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<LmsAssignmentSubmissionModel?> GetLmsAssignmentSubmissionById(Int32  lmsassignmentsubmission)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<LmsAssignmentSubmissionModel?>(LmsAssignmentSubmissionSQLQuery.GetById, new { Id = lmsassignmentsubmission });


                return result;
        }
        public async Task<List<LmsAssignmentSubmissionModel>> GetAllLmsAssignmentSubmission()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<LmsAssignmentSubmissionModel>(LmsAssignmentSubmissionSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetLmsAssignmentSubmission(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "LmsAssignmentSubmission.Id",
                ["LmsCourseContentId_LmsCourseContent"] = "LmsCourseContent_alias1.ContentTitle",
                ["StudentId_StudentProfile"] = "StudentProfile_alias2.FullName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                LmsAssignmentSubmissionSQLQuery.BaseQuery,
                LmsAssignmentSubmissionSQLQuery.CountQuery,
                orderBy: "LmsAssignmentSubmission.Id",
                tableAlias: "LmsAssignmentSubmission",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<LmsAssignmentSubmissionModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetLmsAssignmentSubmission_LmsAssignmentSubmissionListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "LmsAssignmentSubmission.Id",
                ["LmsCourseContentId_LmsCourseContent"] = "LmsCourseContent_alias1.ContentTitle",
                ["StudentId_StudentProfile"] = "StudentProfile_alias2.FullName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                LmsAssignmentSubmissionSQLQuery.BaseQuery_LmsAssignmentSubmissionListProfile,
                LmsAssignmentSubmissionSQLQuery.CountQuery_LmsAssignmentSubmissionListProfile,
                orderBy: "LmsAssignmentSubmission.Id",
                tableAlias: "LmsAssignmentSubmission",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<LmsAssignmentSubmissionListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateLmsAssignmentSubmission(LmsAssignmentSubmissionModel lmsassignmentsubmission)
        {
            lmsassignmentsubmission.CREATEDBY = _userInfo.UserId;
            lmsassignmentsubmission.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(LmsAssignmentSubmissionSQLQuery.Create, lmsassignmentsubmission);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create LmsAssignmentSubmission" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateLmsAssignmentSubmission(LmsAssignmentSubmissionModel lmsassignmentsubmission)
        {
            lmsassignmentsubmission.MODIFIEDBY = _userInfo.UserId;
            lmsassignmentsubmission.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(LmsAssignmentSubmissionSQLQuery.Update, lmsassignmentsubmission);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = lmsassignmentsubmission.ID,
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

        public async Task<bool> DeleteLmsAssignmentSubmission(Int32 lmsassignmentsubmission)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(LmsAssignmentSubmissionSQLQuery.Delete, new { Id = lmsassignmentsubmission });
            return rows > 0;
        }

        #endregion

        #region Post & Put for LmsAssignmentSubmissionForm
        public async Task<CreationResponseModel<Int32>> CreateLmsAssignmentSubmissionForm(LmsAssignmentSubmissionModel lmsassignmentsubmission)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(LmsAssignmentSubmissionSQLQuery.CreateLmsAssignmentSubmissionForm, lmsassignmentsubmission);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateLmsAssignmentSubmissionForm(LmsAssignmentSubmissionModel lmsassignmentsubmission)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(LmsAssignmentSubmissionSQLQuery.UpdateLmsAssignmentSubmissionForm, lmsassignmentsubmission);
             return new CreationResponseModel<Int32>{Id=lmsassignmentsubmission.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<LmsAssignmentSubmissionReferenceResponse>> GetLmsAssignmentSubmissionReferencesAsync(Int32 lmsassignmentsubmissionId)
        {
            var allResponses = new List<LmsAssignmentSubmissionReferenceResponse>();

            return allResponses;
        }

        #endregion

    }
}
