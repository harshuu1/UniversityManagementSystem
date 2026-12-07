using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.ExamSession;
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
using Application.Modules.ExamSession.Queries;
using Entities.Models.Auth;

using DTOs.ExamSession.List;
using Services.Helper;
namespace Repositories
{
    public class ExamSessionRepository(DbContext context, UserInfo userInfo) : IExamSession
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<ExamSessionModel?> GetExamSessionById(Int32  examsession)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<ExamSessionModel?>(ExamSessionSQLQuery.GetById, new { Id = examsession });


                return result;
        }
        public async Task<List<ExamSessionModel>> GetAllExamSession()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<ExamSessionModel>(ExamSessionSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetExamSession(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ExamSession.Id",
                ["AcademicSessionId_AcademicSession"] = "AcademicSession_alias1.SessionName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ExamSessionSQLQuery.BaseQuery,
                ExamSessionSQLQuery.CountQuery,
                orderBy: "ExamSession.Id",
                tableAlias: "ExamSession",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<ExamSessionModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetExamSession_ExamSessionListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ExamSession.Id",
                ["AcademicSessionId_AcademicSession"] = "AcademicSession_alias1.SessionName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ExamSessionSQLQuery.BaseQuery_ExamSessionListProfile,
                ExamSessionSQLQuery.CountQuery_ExamSessionListProfile,
                orderBy: "ExamSession.Id",
                tableAlias: "ExamSession",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<ExamSessionListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateExamSession(ExamSessionModel examsession)
        {
            examsession.CREATEDBY = _userInfo.UserId;
            examsession.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(ExamSessionSQLQuery.Create, examsession);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create ExamSession" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateExamSession(ExamSessionModel examsession)
        {
            examsession.MODIFIEDBY = _userInfo.UserId;
            examsession.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(ExamSessionSQLQuery.Update, examsession);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = examsession.ID,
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

        public async Task<bool> DeleteExamSession(Int32 examsession)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(ExamSessionSQLQuery.Delete, new { Id = examsession });
            return rows > 0;
        }

        #endregion

        #region Post & Put for ExamSessionForm
        public async Task<CreationResponseModel<Int32>> CreateExamSessionForm(ExamSessionModel examsession)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(ExamSessionSQLQuery.CreateExamSessionForm, examsession);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateExamSessionForm(ExamSessionModel examsession)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(ExamSessionSQLQuery.UpdateExamSessionForm, examsession);
             return new CreationResponseModel<Int32>{Id=examsession.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<ExamSessionReferenceResponse>> GetExamSessionAllControlReferencesAsync(Int32 examsessionId)
         {
             using var connection = _context.CreateConnection();
             var response = new ExamSessionReferenceResponse
             {
                ExamSessionId = examsessionId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("ExamRegistration","ExamSessionId","ExamSession","ExamTitle","Exam Session","ExamRegistrationForm"),
               ("ExamMarksEntry","ExamSessionId","ExamSession","ExamTitle","Exam Session","ExamMarksEntryForm"),
               ("ExamResultRecord","ExamSessionId","ExamSession","ExamTitle","Exam Session","ExamResultRecordForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @examsessionId";

               var values = (await connection.QueryAsync<string>(sql, new { examsessionId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @examsessionId";

               var values = (await connection.QueryAsync<string>(sql, new { examsessionId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<ExamSessionReferenceResponse> { response };
         }
         private static void InitResponseBuckets(ExamSessionReferenceResponse response,string formName,string uiLabel)
         {
             if (!response.ChildTableNames.Contains(formName))
               response.ChildTableNames.Add(formName);

             if (!response.ParentFieldByTable.ContainsKey(formName))
               response.ParentFieldByTable[formName] = new List<string>();

             if (!response.ParentFieldByTable[formName].Contains(uiLabel))
               response.ParentFieldByTable[formName].Add(uiLabel);

             if (!response.NamesByTable.ContainsKey(formName))
               response.NamesByTable[formName] = new List<string>();
         }
        public async Task<IEnumerable<ExamSessionReferenceResponse>> GetExamSessionReferencesAsync(Int32 examsessionId)
        {
            var allResponses = new List<ExamSessionReferenceResponse>();

            var checkboxResponses = await GetExamSessionAllControlReferencesAsync(examsessionId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetExamSessionAllControlReferencesAsync(examsessionId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
