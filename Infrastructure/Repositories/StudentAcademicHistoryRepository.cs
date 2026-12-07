using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.StudentAcademicHistory;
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
using Application.Modules.StudentAcademicHistory.Queries;
using Entities.Models.Auth;

using DTOs.StudentAcademicHistory.List;
using Services.Helper;
namespace Repositories
{
    public class StudentAcademicHistoryRepository(DbContext context, UserInfo userInfo) : IStudentAcademicHistory
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<StudentAcademicHistoryModel?> GetStudentAcademicHistoryById(Int32  studentacademichistory)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<StudentAcademicHistoryModel?>(StudentAcademicHistorySQLQuery.GetById, new { Id = studentacademichistory });


                return result;
        }
        public async Task<List<StudentAcademicHistoryModel>> GetAllStudentAcademicHistory()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<StudentAcademicHistoryModel>(StudentAcademicHistorySQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetStudentAcademicHistory(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "StudentAcademicHistory.Id",
                ["StudentId_StudentProfile"] = "StudentProfile_alias1.StudentIdCode",
                ["AcademicSessionId_AcademicSession"] = "AcademicSession_alias2.SessionName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                StudentAcademicHistorySQLQuery.BaseQuery,
                StudentAcademicHistorySQLQuery.CountQuery,
                orderBy: "StudentAcademicHistory.Id",
                tableAlias: "StudentAcademicHistory",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<StudentAcademicHistoryModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetStudentAcademicHistory_StudentAcademicHistoryListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "StudentAcademicHistory.Id",
                ["StudentId_StudentProfile"] = "StudentProfile_alias1.StudentIdCode",
                ["AcademicSessionId_AcademicSession"] = "AcademicSession_alias2.SessionName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                StudentAcademicHistorySQLQuery.BaseQuery_StudentAcademicHistoryListProfile,
                StudentAcademicHistorySQLQuery.CountQuery_StudentAcademicHistoryListProfile,
                orderBy: "StudentAcademicHistory.Id",
                tableAlias: "StudentAcademicHistory",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<StudentAcademicHistoryListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateStudentAcademicHistory(StudentAcademicHistoryModel studentacademichistory)
        {
            studentacademichistory.CREATEDBY = _userInfo.UserId;
            studentacademichistory.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(StudentAcademicHistorySQLQuery.Create, studentacademichistory);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create StudentAcademicHistory" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateStudentAcademicHistory(StudentAcademicHistoryModel studentacademichistory)
        {
            studentacademichistory.MODIFIEDBY = _userInfo.UserId;
            studentacademichistory.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(StudentAcademicHistorySQLQuery.Update, studentacademichistory);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = studentacademichistory.ID,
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

        public async Task<bool> DeleteStudentAcademicHistory(Int32 studentacademichistory)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(StudentAcademicHistorySQLQuery.Delete, new { Id = studentacademichistory });
            return rows > 0;
        }

        #endregion

        #region Post & Put for StudentAcademicHistoryForm
        public async Task<CreationResponseModel<Int32>> CreateStudentAcademicHistoryForm(StudentAcademicHistoryModel studentacademichistory)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(StudentAcademicHistorySQLQuery.CreateStudentAcademicHistoryForm, studentacademichistory);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateStudentAcademicHistoryForm(StudentAcademicHistoryModel studentacademichistory)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(StudentAcademicHistorySQLQuery.UpdateStudentAcademicHistoryForm, studentacademichistory);
             return new CreationResponseModel<Int32>{Id=studentacademichistory.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<StudentAcademicHistoryReferenceResponse>> GetStudentAcademicHistoryReferencesAsync(Int32 studentacademichistoryId)
        {
            var allResponses = new List<StudentAcademicHistoryReferenceResponse>();

            return allResponses;
        }

        #endregion

    }
}
