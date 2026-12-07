using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.ExamResultRecord;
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
using Application.Modules.ExamResultRecord.Queries;
using Entities.Models.Auth;

using DTOs.ExamResultRecord.List;
using Services.Helper;
namespace Repositories
{
    public class ExamResultRecordRepository(DbContext context, UserInfo userInfo) : IExamResultRecord
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<ExamResultRecordModel?> GetExamResultRecordById(Int32  examresultrecord)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<ExamResultRecordModel?>(ExamResultRecordSQLQuery.GetById, new { Id = examresultrecord });


                return result;
        }
        public async Task<List<ExamResultRecordModel>> GetAllExamResultRecord()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<ExamResultRecordModel>(ExamResultRecordSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetExamResultRecord(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ExamResultRecord.Id",
                ["ExamSessionId_ExamSession"] = "ExamSession_alias1.ExamTitle",
                ["StudentId_StudentProfile"] = "StudentProfile_alias2.FullName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ExamResultRecordSQLQuery.BaseQuery,
                ExamResultRecordSQLQuery.CountQuery,
                orderBy: "ExamResultRecord.Id",
                tableAlias: "ExamResultRecord",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<ExamResultRecordModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetExamResultRecord_ExamResultRecordListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ExamResultRecord.Id",
                ["ExamSessionId_ExamSession"] = "ExamSession_alias1.ExamTitle",
                ["StudentId_StudentProfile"] = "StudentProfile_alias2.FullName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ExamResultRecordSQLQuery.BaseQuery_ExamResultRecordListProfile,
                ExamResultRecordSQLQuery.CountQuery_ExamResultRecordListProfile,
                orderBy: "ExamResultRecord.Id",
                tableAlias: "ExamResultRecord",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<ExamResultRecordListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateExamResultRecord(ExamResultRecordModel examresultrecord)
        {
            examresultrecord.CREATEDBY = _userInfo.UserId;
            examresultrecord.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(ExamResultRecordSQLQuery.Create, examresultrecord);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create ExamResultRecord" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateExamResultRecord(ExamResultRecordModel examresultrecord)
        {
            examresultrecord.MODIFIEDBY = _userInfo.UserId;
            examresultrecord.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(ExamResultRecordSQLQuery.Update, examresultrecord);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = examresultrecord.ID,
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

        public async Task<bool> DeleteExamResultRecord(Int32 examresultrecord)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(ExamResultRecordSQLQuery.Delete, new { Id = examresultrecord });
            return rows > 0;
        }

        #endregion

        #region Post & Put for ExamResultRecordForm
        public async Task<CreationResponseModel<Int32>> CreateExamResultRecordForm(ExamResultRecordModel examresultrecord)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(ExamResultRecordSQLQuery.CreateExamResultRecordForm, examresultrecord);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateExamResultRecordForm(ExamResultRecordModel examresultrecord)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(ExamResultRecordSQLQuery.UpdateExamResultRecordForm, examresultrecord);
             return new CreationResponseModel<Int32>{Id=examresultrecord.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<ExamResultRecordReferenceResponse>> GetExamResultRecordReferencesAsync(Int32 examresultrecordId)
        {
            var allResponses = new List<ExamResultRecordReferenceResponse>();

            return allResponses;
        }

        #endregion

    }
}
