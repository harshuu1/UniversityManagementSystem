using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.Designation;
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
using Application.Modules.Designation.Queries;
using Entities.Models.Auth;

using DTOs.Designation.List;
using Services.Helper;
namespace Repositories
{
    public class DesignationRepository(DbContext context, UserInfo userInfo) : IDesignation
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<DesignationModel?> GetDesignationById(Int32  designation)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<DesignationModel?>(DesignationSQLQuery.GetById, new { Id = designation });


                return result;
        }
        public async Task<List<DesignationModel>> GetAllDesignation()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<DesignationModel>(DesignationSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetDesignation(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "Designation.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                DesignationSQLQuery.BaseQuery,
                DesignationSQLQuery.CountQuery,
                orderBy: "Designation.Id",
                tableAlias: "Designation",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<DesignationModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetDesignation_DesignationListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "Designation.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                DesignationSQLQuery.BaseQuery_DesignationListProfile,
                DesignationSQLQuery.CountQuery_DesignationListProfile,
                orderBy: "Designation.Id",
                tableAlias: "Designation",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<DesignationListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateDesignation(DesignationModel designation)
        {
            designation.CREATEDBY = _userInfo.UserId;
            designation.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(DesignationSQLQuery.Create, designation);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create Designation" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateDesignation(DesignationModel designation)
        {
            designation.MODIFIEDBY = _userInfo.UserId;
            designation.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(DesignationSQLQuery.Update, designation);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = designation.ID,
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

        public async Task<bool> DeleteDesignation(Int32 designation)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(DesignationSQLQuery.Delete, new { Id = designation });
            return rows > 0;
        }

        #endregion

        #region Post & Put for DesignationForm
        public async Task<CreationResponseModel<Int32>> CreateDesignationForm(DesignationModel designation)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(DesignationSQLQuery.CreateDesignationForm, designation);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateDesignationForm(DesignationModel designation)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(DesignationSQLQuery.UpdateDesignationForm, designation);
             return new CreationResponseModel<Int32>{Id=designation.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<DesignationReferenceResponse>> GetDesignationAllControlReferencesAsync(Int32 designationId)
         {
             using var connection = _context.CreateConnection();
             var response = new DesignationReferenceResponse
             {
                DesignationId = designationId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("FacultyMember","DesignationId","Designation","DesignationTitle","Academic Rank","FacultyMemberForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @designationId";

               var values = (await connection.QueryAsync<string>(sql, new { designationId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @designationId";

               var values = (await connection.QueryAsync<string>(sql, new { designationId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<DesignationReferenceResponse> { response };
         }
         private static void InitResponseBuckets(DesignationReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<DesignationReferenceResponse>> GetDesignationReferencesAsync(Int32 designationId)
        {
            var allResponses = new List<DesignationReferenceResponse>();

            var checkboxResponses = await GetDesignationAllControlReferencesAsync(designationId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetDesignationAllControlReferencesAsync(designationId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
