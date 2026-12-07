using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.LmsCourseContent;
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
using Application.Modules.LmsCourseContent.Queries;
using Entities.Models.Auth;

using DTOs.LmsCourseContent.List;
using Services.Helper;
namespace Repositories
{
    public class LmsCourseContentRepository(DbContext context, UserInfo userInfo) : ILmsCourseContent
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<LmsCourseContentModel?> GetLmsCourseContentById(Int32  lmscoursecontent)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<LmsCourseContentModel?>(LmsCourseContentSQLQuery.GetById, new { Id = lmscoursecontent });


                return result;
        }
        public async Task<List<LmsCourseContentModel>> GetAllLmsCourseContent()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<LmsCourseContentModel>(LmsCourseContentSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetLmsCourseContent(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "LmsCourseContent.Id",
                ["SubjectId_AcademicSubject"] = "AcademicSubject_alias1.SubjectName",
                ["FacultyId_FacultyMember"] = "FacultyMember_alias2.FullName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                LmsCourseContentSQLQuery.BaseQuery,
                LmsCourseContentSQLQuery.CountQuery,
                orderBy: "LmsCourseContent.Id",
                tableAlias: "LmsCourseContent",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<LmsCourseContentModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetLmsCourseContent_LmsCourseContentListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "LmsCourseContent.Id",
                ["SubjectId_AcademicSubject"] = "AcademicSubject_alias1.SubjectName",
                ["FacultyId_FacultyMember"] = "FacultyMember_alias2.FullName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                LmsCourseContentSQLQuery.BaseQuery_LmsCourseContentListProfile,
                LmsCourseContentSQLQuery.CountQuery_LmsCourseContentListProfile,
                orderBy: "LmsCourseContent.Id",
                tableAlias: "LmsCourseContent",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<LmsCourseContentListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateLmsCourseContent(LmsCourseContentModel lmscoursecontent)
        {
            lmscoursecontent.CREATEDBY = _userInfo.UserId;
            lmscoursecontent.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(LmsCourseContentSQLQuery.Create, lmscoursecontent);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create LmsCourseContent" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateLmsCourseContent(LmsCourseContentModel lmscoursecontent)
        {
            lmscoursecontent.MODIFIEDBY = _userInfo.UserId;
            lmscoursecontent.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(LmsCourseContentSQLQuery.Update, lmscoursecontent);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = lmscoursecontent.ID,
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

        public async Task<bool> DeleteLmsCourseContent(Int32 lmscoursecontent)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(LmsCourseContentSQLQuery.Delete, new { Id = lmscoursecontent });
            return rows > 0;
        }

        #endregion

        #region Post & Put for LmsCourseContentForm
        public async Task<CreationResponseModel<Int32>> CreateLmsCourseContentForm(LmsCourseContentModel lmscoursecontent)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(LmsCourseContentSQLQuery.CreateLmsCourseContentForm, lmscoursecontent);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateLmsCourseContentForm(LmsCourseContentModel lmscoursecontent)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(LmsCourseContentSQLQuery.UpdateLmsCourseContentForm, lmscoursecontent);
             return new CreationResponseModel<Int32>{Id=lmscoursecontent.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<LmsCourseContentReferenceResponse>> GetLmsCourseContentAllControlReferencesAsync(Int32 lmscoursecontentId)
         {
             using var connection = _context.CreateConnection();
             var response = new LmsCourseContentReferenceResponse
             {
                LmsCourseContentId = lmscoursecontentId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("LmsAssignmentSubmission","LmsCourseContentId","LmsCourseContent","ContentTitle","Assignment / Quiz","LmsAssignmentSubmissionForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @lmscoursecontentId";

               var values = (await connection.QueryAsync<string>(sql, new { lmscoursecontentId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @lmscoursecontentId";

               var values = (await connection.QueryAsync<string>(sql, new { lmscoursecontentId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<LmsCourseContentReferenceResponse> { response };
         }
         private static void InitResponseBuckets(LmsCourseContentReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<LmsCourseContentReferenceResponse>> GetLmsCourseContentReferencesAsync(Int32 lmscoursecontentId)
        {
            var allResponses = new List<LmsCourseContentReferenceResponse>();

            var checkboxResponses = await GetLmsCourseContentAllControlReferencesAsync(lmscoursecontentId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetLmsCourseContentAllControlReferencesAsync(lmscoursecontentId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
