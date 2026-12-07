using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.AccreditationFramework;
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
using Application.Modules.AccreditationFramework.Queries;
using Entities.Models.Auth;

using DTOs.AccreditationFramework.List;
using Services.Helper;
namespace Repositories
{
    public class AccreditationFrameworkRepository(DbContext context, UserInfo userInfo) : IAccreditationFramework
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<AccreditationFrameworkModel?> GetAccreditationFrameworkById(Int32  accreditationframework)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<AccreditationFrameworkModel?>(AccreditationFrameworkSQLQuery.GetById, new { Id = accreditationframework });


                return result;
        }
        public async Task<List<AccreditationFrameworkModel>> GetAllAccreditationFramework()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<AccreditationFrameworkModel>(AccreditationFrameworkSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetAccreditationFramework(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "AccreditationFramework.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                AccreditationFrameworkSQLQuery.BaseQuery,
                AccreditationFrameworkSQLQuery.CountQuery,
                orderBy: "AccreditationFramework.Id",
                tableAlias: "AccreditationFramework",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<AccreditationFrameworkModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetAccreditationFramework_AccreditationFrameworkListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "AccreditationFramework.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                AccreditationFrameworkSQLQuery.BaseQuery_AccreditationFrameworkListProfile,
                AccreditationFrameworkSQLQuery.CountQuery_AccreditationFrameworkListProfile,
                orderBy: "AccreditationFramework.Id",
                tableAlias: "AccreditationFramework",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<AccreditationFrameworkListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateAccreditationFramework(AccreditationFrameworkModel accreditationframework)
        {
            accreditationframework.CREATEDBY = _userInfo.UserId;
            accreditationframework.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(AccreditationFrameworkSQLQuery.Create, accreditationframework);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create AccreditationFramework" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateAccreditationFramework(AccreditationFrameworkModel accreditationframework)
        {
            accreditationframework.MODIFIEDBY = _userInfo.UserId;
            accreditationframework.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(AccreditationFrameworkSQLQuery.Update, accreditationframework);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = accreditationframework.ID,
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

        public async Task<bool> DeleteAccreditationFramework(Int32 accreditationframework)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(AccreditationFrameworkSQLQuery.Delete, new { Id = accreditationframework });
            return rows > 0;
        }

        #endregion

        #region Post & Put for AccreditationFrameworkForm
        public async Task<CreationResponseModel<Int32>> CreateAccreditationFrameworkForm(AccreditationFrameworkModel accreditationframework)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(AccreditationFrameworkSQLQuery.CreateAccreditationFrameworkForm, accreditationframework);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateAccreditationFrameworkForm(AccreditationFrameworkModel accreditationframework)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(AccreditationFrameworkSQLQuery.UpdateAccreditationFrameworkForm, accreditationframework);
             return new CreationResponseModel<Int32>{Id=accreditationframework.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<AccreditationFrameworkReferenceResponse>> GetAccreditationFrameworkAllControlReferencesAsync(Int32 accreditationframeworkId)
         {
             using var connection = _context.CreateConnection();
             var response = new AccreditationFrameworkReferenceResponse
             {
                AccreditationFrameworkId = accreditationframeworkId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("IqacCriterion","FrameworkId","AccreditationFramework","FrameworkName","Accreditation Framework","IqacCriterionForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @accreditationframeworkId";

               var values = (await connection.QueryAsync<string>(sql, new { accreditationframeworkId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @accreditationframeworkId";

               var values = (await connection.QueryAsync<string>(sql, new { accreditationframeworkId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<AccreditationFrameworkReferenceResponse> { response };
         }
         private static void InitResponseBuckets(AccreditationFrameworkReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<AccreditationFrameworkReferenceResponse>> GetAccreditationFrameworkReferencesAsync(Int32 accreditationframeworkId)
        {
            var allResponses = new List<AccreditationFrameworkReferenceResponse>();

            var checkboxResponses = await GetAccreditationFrameworkAllControlReferencesAsync(accreditationframeworkId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetAccreditationFrameworkAllControlReferencesAsync(accreditationframeworkId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
