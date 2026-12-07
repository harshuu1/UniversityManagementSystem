using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.AdmissionSession;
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
using Application.Modules.AdmissionSession.Queries;
using Entities.Models.Auth;

using DTOs.AdmissionSession.List;
using Services.Helper;
namespace Repositories
{
    public class AdmissionSessionRepository(DbContext context, UserInfo userInfo) : IAdmissionSession
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<AdmissionSessionModel?> GetAdmissionSessionById(Int32  admissionsession)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(AdmissionSessionSQLQuery.GetById, "AdmissionSession", userPlantId) : AdmissionSessionSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<AdmissionSessionModel?>(sqlById, new { Id = admissionsession, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<AdmissionSessionModel>> GetAllAdmissionSession()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(AdmissionSessionSQLQuery.Get, "AdmissionSession", userPlantId) : AdmissionSessionSQLQuery.Get;
               var result= await connection.QueryAsync<AdmissionSessionModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetAdmissionSession(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "AdmissionSession.Id",
                ["AcademicSessionId_AcademicSession"] = "AcademicSession_alias1.SessionName",
                ["PlantId_Campus"] = "Campus_alias2.CampusName",
                ["ProgramId_AcademicProgram"] = "AcademicProgram_alias3.ProgramName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[AdmissionSession].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                AdmissionSessionSQLQuery.BaseQuery,
                AdmissionSessionSQLQuery.CountQuery,
                orderBy: "AdmissionSession.Id",
                tableAlias: "AdmissionSession",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<AdmissionSessionModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetAdmissionSession_AdmissionSessionListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "AdmissionSession.Id",
                ["AcademicSessionId_AcademicSession"] = "AcademicSession_alias1.SessionName",
                ["PlantId_Campus"] = "Campus_alias2.CampusName",
                ["ProgramId_AcademicProgram"] = "AcademicProgram_alias3.ProgramName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[AdmissionSession].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                AdmissionSessionSQLQuery.BaseQuery_AdmissionSessionListProfile,
                AdmissionSessionSQLQuery.CountQuery_AdmissionSessionListProfile,
                orderBy: "AdmissionSession.Id",
                tableAlias: "AdmissionSession",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<AdmissionSessionListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateAdmissionSession(AdmissionSessionModel admissionsession)
        {
            admissionsession.CREATEDBY = _userInfo.UserId;
            admissionsession.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(admissionsession, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(AdmissionSessionSQLQuery.Create, admissionsession);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create AdmissionSession" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateAdmissionSession(AdmissionSessionModel admissionsession)
        {
            admissionsession.MODIFIEDBY = _userInfo.UserId;
            admissionsession.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(AdmissionSessionSQLQuery.GetById, "AdmissionSession", userPlantId), new { Id = admissionsession.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(admissionsession, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(AdmissionSessionSQLQuery.Update, admissionsession);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = admissionsession.ID,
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

        public async Task<bool> DeleteAdmissionSession(Int32 admissionsession)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(AdmissionSessionSQLQuery.Delete, "", userPlantId) : AdmissionSessionSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = admissionsession, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for AdmissionSessionForm
        public async Task<CreationResponseModel<Int32>> CreateAdmissionSessionForm(AdmissionSessionModel admissionsession)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(admissionsession, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(AdmissionSessionSQLQuery.CreateAdmissionSessionForm, admissionsession);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateAdmissionSessionForm(AdmissionSessionModel admissionsession)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(AdmissionSessionSQLQuery.GetById, "AdmissionSession", userPlantId), new { Id = admissionsession.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(admissionsession, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(AdmissionSessionSQLQuery.UpdateAdmissionSessionForm, admissionsession);
             return new CreationResponseModel<Int32>{Id=admissionsession.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<AdmissionSessionReferenceResponse>> GetAdmissionSessionAllControlReferencesAsync(Int32 admissionsessionId)
         {
             using var connection = _context.CreateConnection();
             var response = new AdmissionSessionReferenceResponse
             {
                AdmissionSessionId = admissionsessionId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("AdmissionApplication","AdmissionSessionId","AdmissionSession","Title","Admission Session (Cascades by Campus)","AdmissionApplicationForm"),
               ("AdmissionApplication","AdmissionSessionId","AdmissionSession","PlantId","Admission Session (Cascades by Campus)","AdmissionApplicationForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @admissionsessionId";

               var values = (await connection.QueryAsync<string>(sql, new { admissionsessionId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @admissionsessionId";

               var values = (await connection.QueryAsync<string>(sql, new { admissionsessionId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<AdmissionSessionReferenceResponse> { response };
         }
         private static void InitResponseBuckets(AdmissionSessionReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<AdmissionSessionReferenceResponse>> GetAdmissionSessionReferencesAsync(Int32 admissionsessionId)
        {
            var allResponses = new List<AdmissionSessionReferenceResponse>();

            var checkboxResponses = await GetAdmissionSessionAllControlReferencesAsync(admissionsessionId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetAdmissionSessionAllControlReferencesAsync(admissionsessionId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
