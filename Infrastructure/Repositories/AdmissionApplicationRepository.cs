using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.AdmissionApplication;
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
using Application.Modules.AdmissionApplication.Queries;
using Entities.Models.Auth;
using Entities.Models.AdmissionSession;

using DTOs.AdmissionApplication.List;
using Services.Helper;
namespace Repositories
{
    public class AdmissionApplicationRepository(DbContext context, UserInfo userInfo) : IAdmissionApplication
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region AdmissionSessionDropDown Method
        public async Task<IEnumerable<AdmissionSessionModel>>  GetAdmissionSessionByPlantId(Int32 PlantId)
        {

            using var connection = _context.CreateConnection();
                return await connection.QueryAsync<AdmissionSessionModel>(AdmissionApplicationSQLQuery.AdmissionSessionbyCampus, new {PlantId});
        }
            #endregion

        #region GET

        public async Task<AdmissionApplicationModel?> GetAdmissionApplicationById(Int32  admissionapplication)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(AdmissionApplicationSQLQuery.GetById, "AdmissionApplication", userPlantId) : AdmissionApplicationSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<AdmissionApplicationModel?>(sqlById, new { Id = admissionapplication, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<AdmissionApplicationModel>> GetAllAdmissionApplication()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(AdmissionApplicationSQLQuery.Get, "AdmissionApplication", userPlantId) : AdmissionApplicationSQLQuery.Get;
               var result= await connection.QueryAsync<AdmissionApplicationModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetAdmissionApplication(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "AdmissionApplication.Id",
                ["PlantId_Campus"] = "Campus_alias1.CampusName",
                ["AdmissionSessionId_AdmissionSession"] = "AdmissionSession_alias2.Title",
                ["ProgramId_AcademicProgram"] = "AcademicProgram_alias3.ProgramName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[AdmissionApplication].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                AdmissionApplicationSQLQuery.BaseQuery,
                AdmissionApplicationSQLQuery.CountQuery,
                orderBy: "AdmissionApplication.Id",
                tableAlias: "AdmissionApplication",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<AdmissionApplicationModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetAdmissionApplication_AdmissionApplicationListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "AdmissionApplication.Id",
                ["PlantId_Campus"] = "Campus_alias1.CampusName",
                ["AdmissionSessionId_AdmissionSession"] = "AdmissionSession_alias2.Title",
                ["ProgramId_AcademicProgram"] = "AcademicProgram_alias3.ProgramName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[AdmissionApplication].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                AdmissionApplicationSQLQuery.BaseQuery_AdmissionApplicationListProfile,
                AdmissionApplicationSQLQuery.CountQuery_AdmissionApplicationListProfile,
                orderBy: "AdmissionApplication.Id",
                tableAlias: "AdmissionApplication",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<AdmissionApplicationListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateAdmissionApplication(AdmissionApplicationModel admissionapplication)
        {
            admissionapplication.CREATEDBY = _userInfo.UserId;
            admissionapplication.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(admissionapplication, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(AdmissionApplicationSQLQuery.Create, admissionapplication);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create AdmissionApplication" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateAdmissionApplication(AdmissionApplicationModel admissionapplication)
        {
            admissionapplication.MODIFIEDBY = _userInfo.UserId;
            admissionapplication.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(AdmissionApplicationSQLQuery.GetById, "AdmissionApplication", userPlantId), new { Id = admissionapplication.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(admissionapplication, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(AdmissionApplicationSQLQuery.Update, admissionapplication);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = admissionapplication.ID,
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

        public async Task<bool> DeleteAdmissionApplication(Int32 admissionapplication)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(AdmissionApplicationSQLQuery.Delete, "", userPlantId) : AdmissionApplicationSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = admissionapplication, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for AdmissionApplicationForm
        public async Task<CreationResponseModel<Int32>> CreateAdmissionApplicationForm(AdmissionApplicationModel admissionapplication)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(admissionapplication, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(AdmissionApplicationSQLQuery.CreateAdmissionApplicationForm, admissionapplication);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateAdmissionApplicationForm(AdmissionApplicationModel admissionapplication)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(AdmissionApplicationSQLQuery.GetById, "AdmissionApplication", userPlantId), new { Id = admissionapplication.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(admissionapplication, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(AdmissionApplicationSQLQuery.UpdateAdmissionApplicationForm, admissionapplication);
             return new CreationResponseModel<Int32>{Id=admissionapplication.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<AdmissionApplicationReferenceResponse>> GetAdmissionApplicationAllControlReferencesAsync(Int32 admissionapplicationId)
         {
             using var connection = _context.CreateConnection();
             var response = new AdmissionApplicationReferenceResponse
             {
                AdmissionApplicationId = admissionapplicationId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("AdmissionApplication","AdmissionSessionId","AdmissionApplication","PlantId","Admission Session (Cascades by Campus)","AdmissionApplicationForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @admissionapplicationId";

               var values = (await connection.QueryAsync<string>(sql, new { admissionapplicationId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @admissionapplicationId";

               var values = (await connection.QueryAsync<string>(sql, new { admissionapplicationId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<AdmissionApplicationReferenceResponse> { response };
         }
         private static void InitResponseBuckets(AdmissionApplicationReferenceResponse response,string formName,string uiLabel)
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
        private async Task<IEnumerable<AdmissionApplicationReferenceResponse>> GetAdmissionApplicationDocumentReferencesAsync(Int32 admissionapplicationId)
        {
            using var connection = _context.CreateConnection();

            var response = new AdmissionApplicationReferenceResponse()
            {
                AdmissionApplicationId = admissionapplicationId,
                ChildTableNames = new List<string>(),
                NamesByTable = new Dictionary<string, List<string>>(),
                MoreCountByTable = new Dictionary<string, int>(),
                DocumentName = new List<string>()
            };

            var childTableMappings = new List<(string TableName, string ForeignKey, string FormName)>
            {
                ("AdmissionApplicationFormDocument", "AdmissionApplicationFormId", "AdmissionApplicationFormDocument")
            };
            foreach (var map in childTableMappings)
            {
                var sql = $@"
                SELECT D.Name
                FROM [app].{map.TableName} CT
                INNER JOIN [admin].Documents D ON D.Id = CT.DocumentID
                WHERE CT.{map.ForeignKey} = @admissionapplicationId";
            var refs = (await connection.QueryAsync<string>(sql, new { admissionapplicationId })).ToList();
            if (!refs.Any())
              continue;

                response.HasChildReferences = true;
                response.ChildTableNames.Add(map.FormName);
                var visible = refs.Take(3).ToList();
                 var remaining = refs.Count - visible.Count;
                if (remaining > 0)
                {
                     visible.Add($"+{remaining} more...");
                     response.MoreCountByTable[map.FormName] = remaining;
                }
                response.NamesByTable[map.FormName] = visible;
                response.DocumentName.AddRange(visible);
            }

            return new List<AdmissionApplicationReferenceResponse> { response };
        }
        public async Task<IEnumerable<AdmissionApplicationReferenceResponse>> GetAdmissionApplicationReferencesAsync(Int32 admissionapplicationId)
        {
            var allResponses = new List<AdmissionApplicationReferenceResponse>();

            var checkboxResponses = await GetAdmissionApplicationAllControlReferencesAsync(admissionapplicationId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetAdmissionApplicationAllControlReferencesAsync(admissionapplicationId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            var documentResponses = await GetAdmissionApplicationDocumentReferencesAsync(admissionapplicationId);
            if (documentResponses != null && documentResponses.Any())
            allResponses.AddRange(documentResponses);

            return allResponses;
        }

        #endregion

    }
}
