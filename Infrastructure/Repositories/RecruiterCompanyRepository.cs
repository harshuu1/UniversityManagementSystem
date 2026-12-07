using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.RecruiterCompany;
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
using Application.Modules.RecruiterCompany.Queries;
using Entities.Models.Auth;

using DTOs.RecruiterCompany.List;
using Services.Helper;
namespace Repositories
{
    public class RecruiterCompanyRepository(DbContext context, UserInfo userInfo) : IRecruiterCompany
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<RecruiterCompanyModel?> GetRecruiterCompanyById(Int32  recruitercompany)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<RecruiterCompanyModel?>(RecruiterCompanySQLQuery.GetById, new { Id = recruitercompany });


                return result;
        }
        public async Task<List<RecruiterCompanyModel>> GetAllRecruiterCompany()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<RecruiterCompanyModel>(RecruiterCompanySQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetRecruiterCompany(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "RecruiterCompany.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                RecruiterCompanySQLQuery.BaseQuery,
                RecruiterCompanySQLQuery.CountQuery,
                orderBy: "RecruiterCompany.Id",
                tableAlias: "RecruiterCompany",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<RecruiterCompanyModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetRecruiterCompany_RecruiterCompanyListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "RecruiterCompany.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                RecruiterCompanySQLQuery.BaseQuery_RecruiterCompanyListProfile,
                RecruiterCompanySQLQuery.CountQuery_RecruiterCompanyListProfile,
                orderBy: "RecruiterCompany.Id",
                tableAlias: "RecruiterCompany",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<RecruiterCompanyListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateRecruiterCompany(RecruiterCompanyModel recruitercompany)
        {
            recruitercompany.CREATEDBY = _userInfo.UserId;
            recruitercompany.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(RecruiterCompanySQLQuery.Create, recruitercompany);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create RecruiterCompany" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateRecruiterCompany(RecruiterCompanyModel recruitercompany)
        {
            recruitercompany.MODIFIEDBY = _userInfo.UserId;
            recruitercompany.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(RecruiterCompanySQLQuery.Update, recruitercompany);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = recruitercompany.ID,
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

        public async Task<bool> DeleteRecruiterCompany(Int32 recruitercompany)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(RecruiterCompanySQLQuery.Delete, new { Id = recruitercompany });
            return rows > 0;
        }

        #endregion

        #region Post & Put for RecruiterCompanyForm
        public async Task<CreationResponseModel<Int32>> CreateRecruiterCompanyForm(RecruiterCompanyModel recruitercompany)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(RecruiterCompanySQLQuery.CreateRecruiterCompanyForm, recruitercompany);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateRecruiterCompanyForm(RecruiterCompanyModel recruitercompany)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(RecruiterCompanySQLQuery.UpdateRecruiterCompanyForm, recruitercompany);
             return new CreationResponseModel<Int32>{Id=recruitercompany.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<RecruiterCompanyReferenceResponse>> GetRecruiterCompanyAllControlReferencesAsync(Int32 recruitercompanyId)
         {
             using var connection = _context.CreateConnection();
             var response = new RecruiterCompanyReferenceResponse
             {
                RecruiterCompanyId = recruitercompanyId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("PlacementDrive","RecruiterId","RecruiterCompany","CompanyName","Recruiting Company","PlacementDriveForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @recruitercompanyId";

               var values = (await connection.QueryAsync<string>(sql, new { recruitercompanyId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @recruitercompanyId";

               var values = (await connection.QueryAsync<string>(sql, new { recruitercompanyId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<RecruiterCompanyReferenceResponse> { response };
         }
         private static void InitResponseBuckets(RecruiterCompanyReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<RecruiterCompanyReferenceResponse>> GetRecruiterCompanyReferencesAsync(Int32 recruitercompanyId)
        {
            var allResponses = new List<RecruiterCompanyReferenceResponse>();

            var checkboxResponses = await GetRecruiterCompanyAllControlReferencesAsync(recruitercompanyId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetRecruiterCompanyAllControlReferencesAsync(recruitercompanyId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
