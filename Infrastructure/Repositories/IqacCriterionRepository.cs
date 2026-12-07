using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.IqacCriterion;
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
using Application.Modules.IqacCriterion.Queries;
using Entities.Models.Auth;

using DTOs.IqacCriterion.List;
using Services.Helper;
namespace Repositories
{
    public class IqacCriterionRepository(DbContext context, UserInfo userInfo) : IIqacCriterion
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<IqacCriterionModel?> GetIqacCriterionById(Int32  iqaccriterion)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<IqacCriterionModel?>(IqacCriterionSQLQuery.GetById, new { Id = iqaccriterion });


                return result;
        }
        public async Task<List<IqacCriterionModel>> GetAllIqacCriterion()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<IqacCriterionModel>(IqacCriterionSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetIqacCriterion(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "IqacCriterion.Id",
                ["FrameworkId_AccreditationFramework"] = "AccreditationFramework_alias1.FrameworkName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                IqacCriterionSQLQuery.BaseQuery,
                IqacCriterionSQLQuery.CountQuery,
                orderBy: "IqacCriterion.Id",
                tableAlias: "IqacCriterion",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<IqacCriterionModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetIqacCriterion_IqacCriterionListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "IqacCriterion.Id",
                ["FrameworkId_AccreditationFramework"] = "AccreditationFramework_alias1.FrameworkName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                IqacCriterionSQLQuery.BaseQuery_IqacCriterionListProfile,
                IqacCriterionSQLQuery.CountQuery_IqacCriterionListProfile,
                orderBy: "IqacCriterion.Id",
                tableAlias: "IqacCriterion",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<IqacCriterionListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateIqacCriterion(IqacCriterionModel iqaccriterion)
        {
            iqaccriterion.CREATEDBY = _userInfo.UserId;
            iqaccriterion.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(IqacCriterionSQLQuery.Create, iqaccriterion);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create IqacCriterion" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateIqacCriterion(IqacCriterionModel iqaccriterion)
        {
            iqaccriterion.MODIFIEDBY = _userInfo.UserId;
            iqaccriterion.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(IqacCriterionSQLQuery.Update, iqaccriterion);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = iqaccriterion.ID,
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

        public async Task<bool> DeleteIqacCriterion(Int32 iqaccriterion)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(IqacCriterionSQLQuery.Delete, new { Id = iqaccriterion });
            return rows > 0;
        }

        #endregion

        #region Post & Put for IqacCriterionForm
        public async Task<CreationResponseModel<Int32>> CreateIqacCriterionForm(IqacCriterionModel iqaccriterion)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(IqacCriterionSQLQuery.CreateIqacCriterionForm, iqaccriterion);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateIqacCriterionForm(IqacCriterionModel iqaccriterion)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(IqacCriterionSQLQuery.UpdateIqacCriterionForm, iqaccriterion);
             return new CreationResponseModel<Int32>{Id=iqaccriterion.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<IqacCriterionReferenceResponse>> GetIqacCriterionAllControlReferencesAsync(Int32 iqaccriterionId)
         {
             using var connection = _context.CreateConnection();
             var response = new IqacCriterionReferenceResponse
             {
                IqacCriterionId = iqaccriterionId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("IqacEvidence","CriterionId","IqacCriterion","CriterionTitle","NAAC / NBA Criterion","IqacEvidenceForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @iqaccriterionId";

               var values = (await connection.QueryAsync<string>(sql, new { iqaccriterionId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @iqaccriterionId";

               var values = (await connection.QueryAsync<string>(sql, new { iqaccriterionId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<IqacCriterionReferenceResponse> { response };
         }
         private static void InitResponseBuckets(IqacCriterionReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<IqacCriterionReferenceResponse>> GetIqacCriterionReferencesAsync(Int32 iqaccriterionId)
        {
            var allResponses = new List<IqacCriterionReferenceResponse>();

            var checkboxResponses = await GetIqacCriterionAllControlReferencesAsync(iqaccriterionId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetIqacCriterionAllControlReferencesAsync(iqaccriterionId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
