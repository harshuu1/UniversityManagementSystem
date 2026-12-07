using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.ScholarshipScheme;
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
using Application.Modules.ScholarshipScheme.Queries;
using Entities.Models.Auth;

using DTOs.ScholarshipScheme.List;
using Services.Helper;
namespace Repositories
{
    public class ScholarshipSchemeRepository(DbContext context, UserInfo userInfo) : IScholarshipScheme
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<ScholarshipSchemeModel?> GetScholarshipSchemeById(Int32  scholarshipscheme)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<ScholarshipSchemeModel?>(ScholarshipSchemeSQLQuery.GetById, new { Id = scholarshipscheme });


                return result;
        }
        public async Task<List<ScholarshipSchemeModel>> GetAllScholarshipScheme()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<ScholarshipSchemeModel>(ScholarshipSchemeSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetScholarshipScheme(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ScholarshipScheme.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ScholarshipSchemeSQLQuery.BaseQuery,
                ScholarshipSchemeSQLQuery.CountQuery,
                orderBy: "ScholarshipScheme.Id",
                tableAlias: "ScholarshipScheme",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<ScholarshipSchemeModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetScholarshipScheme_ScholarshipSchemeListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ScholarshipScheme.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ScholarshipSchemeSQLQuery.BaseQuery_ScholarshipSchemeListProfile,
                ScholarshipSchemeSQLQuery.CountQuery_ScholarshipSchemeListProfile,
                orderBy: "ScholarshipScheme.Id",
                tableAlias: "ScholarshipScheme",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<ScholarshipSchemeListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateScholarshipScheme(ScholarshipSchemeModel scholarshipscheme)
        {
            scholarshipscheme.CREATEDBY = _userInfo.UserId;
            scholarshipscheme.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(ScholarshipSchemeSQLQuery.Create, scholarshipscheme);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create ScholarshipScheme" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateScholarshipScheme(ScholarshipSchemeModel scholarshipscheme)
        {
            scholarshipscheme.MODIFIEDBY = _userInfo.UserId;
            scholarshipscheme.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(ScholarshipSchemeSQLQuery.Update, scholarshipscheme);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = scholarshipscheme.ID,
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

        public async Task<bool> DeleteScholarshipScheme(Int32 scholarshipscheme)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(ScholarshipSchemeSQLQuery.Delete, new { Id = scholarshipscheme });
            return rows > 0;
        }

        #endregion

        #region Post & Put for ScholarshipSchemeForm
        public async Task<CreationResponseModel<Int32>> CreateScholarshipSchemeForm(ScholarshipSchemeModel scholarshipscheme)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(ScholarshipSchemeSQLQuery.CreateScholarshipSchemeForm, scholarshipscheme);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateScholarshipSchemeForm(ScholarshipSchemeModel scholarshipscheme)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(ScholarshipSchemeSQLQuery.UpdateScholarshipSchemeForm, scholarshipscheme);
             return new CreationResponseModel<Int32>{Id=scholarshipscheme.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<ScholarshipSchemeReferenceResponse>> GetScholarshipSchemeAllControlReferencesAsync(Int32 scholarshipschemeId)
         {
             using var connection = _context.CreateConnection();
             var response = new ScholarshipSchemeReferenceResponse
             {
                ScholarshipSchemeId = scholarshipschemeId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("ScholarshipAward","SchemeId","ScholarshipScheme","SchemeName","Scholarship Scheme","ScholarshipAwardForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @scholarshipschemeId";

               var values = (await connection.QueryAsync<string>(sql, new { scholarshipschemeId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @scholarshipschemeId";

               var values = (await connection.QueryAsync<string>(sql, new { scholarshipschemeId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<ScholarshipSchemeReferenceResponse> { response };
         }
         private static void InitResponseBuckets(ScholarshipSchemeReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<ScholarshipSchemeReferenceResponse>> GetScholarshipSchemeReferencesAsync(Int32 scholarshipschemeId)
        {
            var allResponses = new List<ScholarshipSchemeReferenceResponse>();

            var checkboxResponses = await GetScholarshipSchemeAllControlReferencesAsync(scholarshipschemeId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetScholarshipSchemeAllControlReferencesAsync(scholarshipschemeId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
