using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.ExamMarksEntry;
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
using Application.Modules.ExamMarksEntry.Queries;
using Entities.Models.Auth;

using DTOs.ExamMarksEntry.List;
using Services.Helper;
namespace Repositories
{
    public class ExamMarksEntryRepository(DbContext context, UserInfo userInfo) : IExamMarksEntry
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<ExamMarksEntryModel?> GetExamMarksEntryById(Int32  exammarksentry)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<ExamMarksEntryModel?>(ExamMarksEntrySQLQuery.GetById, new { Id = exammarksentry });


                return result;
        }
        public async Task<List<ExamMarksEntryModel>> GetAllExamMarksEntry()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<ExamMarksEntryModel>(ExamMarksEntrySQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetExamMarksEntry(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ExamMarksEntry.Id",
                ["ExamSessionId_ExamSession"] = "ExamSession_alias1.ExamTitle",
                ["StudentId_StudentProfile"] = "StudentProfile_alias2.FullName",
                ["SubjectId_AcademicSubject"] = "AcademicSubject_alias3.SubjectName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ExamMarksEntrySQLQuery.BaseQuery,
                ExamMarksEntrySQLQuery.CountQuery,
                orderBy: "ExamMarksEntry.Id",
                tableAlias: "ExamMarksEntry",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<ExamMarksEntryModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetExamMarksEntry_ExamMarksEntryListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ExamMarksEntry.Id",
                ["ExamSessionId_ExamSession"] = "ExamSession_alias1.ExamTitle",
                ["StudentId_StudentProfile"] = "StudentProfile_alias2.FullName",
                ["SubjectId_AcademicSubject"] = "AcademicSubject_alias3.SubjectName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ExamMarksEntrySQLQuery.BaseQuery_ExamMarksEntryListProfile,
                ExamMarksEntrySQLQuery.CountQuery_ExamMarksEntryListProfile,
                orderBy: "ExamMarksEntry.Id",
                tableAlias: "ExamMarksEntry",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<ExamMarksEntryListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateExamMarksEntry(ExamMarksEntryModel exammarksentry)
        {
            exammarksentry.CREATEDBY = _userInfo.UserId;
            exammarksentry.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(ExamMarksEntrySQLQuery.Create, exammarksentry);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create ExamMarksEntry" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateExamMarksEntry(ExamMarksEntryModel exammarksentry)
        {
            exammarksentry.MODIFIEDBY = _userInfo.UserId;
            exammarksentry.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(ExamMarksEntrySQLQuery.Update, exammarksentry);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = exammarksentry.ID,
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

        public async Task<bool> DeleteExamMarksEntry(Int32 exammarksentry)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(ExamMarksEntrySQLQuery.Delete, new { Id = exammarksentry });
            return rows > 0;
        }

        #endregion

        #region Post & Put for ExamMarksEntryForm
        public async Task<CreationResponseModel<Int32>> CreateExamMarksEntryForm(ExamMarksEntryModel exammarksentry)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(ExamMarksEntrySQLQuery.CreateExamMarksEntryForm, exammarksentry);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateExamMarksEntryForm(ExamMarksEntryModel exammarksentry)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(ExamMarksEntrySQLQuery.UpdateExamMarksEntryForm, exammarksentry);
             return new CreationResponseModel<Int32>{Id=exammarksentry.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<ExamMarksEntryReferenceResponse>> GetExamMarksEntryReferencesAsync(Int32 exammarksentryId)
        {
            var allResponses = new List<ExamMarksEntryReferenceResponse>();

            return allResponses;
        }

        #endregion

    }
}
