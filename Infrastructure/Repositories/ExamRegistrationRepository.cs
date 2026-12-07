using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.ExamRegistration;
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
using Application.Modules.ExamRegistration.Queries;
using Entities.Models.Auth;
using Entities.Models.RoomVenue;

using DTOs.ExamRegistration.List;
using Services.Helper;
namespace Repositories
{
    public class ExamRegistrationRepository(DbContext context, UserInfo userInfo) : IExamRegistration
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region RoomVenueDropDown Method
        public async Task<IEnumerable<RoomVenueModel>>  GetRoomVenueByPlantId(Int32 PlantId)
        {

            using var connection = _context.CreateConnection();
                return await connection.QueryAsync<RoomVenueModel>(ExamRegistrationSQLQuery.RoomVenuebyCampus, new {PlantId});
        }
            #endregion

        #region GET

        public async Task<ExamRegistrationModel?> GetExamRegistrationById(Int32  examregistration)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(ExamRegistrationSQLQuery.GetById, "ExamRegistration", userPlantId) : ExamRegistrationSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<ExamRegistrationModel?>(sqlById, new { Id = examregistration, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<ExamRegistrationModel>> GetAllExamRegistration()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(ExamRegistrationSQLQuery.Get, "ExamRegistration", userPlantId) : ExamRegistrationSQLQuery.Get;
               var result= await connection.QueryAsync<ExamRegistrationModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetExamRegistration(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ExamRegistration.Id",
                ["PlantId_Campus"] = "Campus_alias1.CampusName",
                ["ExamSessionId_ExamSession"] = "ExamSession_alias2.ExamTitle",
                ["StudentId_StudentProfile"] = "StudentProfile_alias3.FullName",
                ["ExamCenterId_RoomVenue"] = "RoomVenue_alias4.RoomName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[ExamRegistration].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ExamRegistrationSQLQuery.BaseQuery,
                ExamRegistrationSQLQuery.CountQuery,
                orderBy: "ExamRegistration.Id",
                tableAlias: "ExamRegistration",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<ExamRegistrationModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetExamRegistration_ExamRegistrationListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ExamRegistration.Id",
                ["PlantId_Campus"] = "Campus_alias1.CampusName",
                ["ExamSessionId_ExamSession"] = "ExamSession_alias2.ExamTitle",
                ["StudentId_StudentProfile"] = "StudentProfile_alias3.FullName",
                ["ExamCenterId_RoomVenue"] = "RoomVenue_alias4.RoomName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[ExamRegistration].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ExamRegistrationSQLQuery.BaseQuery_ExamRegistrationListProfile,
                ExamRegistrationSQLQuery.CountQuery_ExamRegistrationListProfile,
                orderBy: "ExamRegistration.Id",
                tableAlias: "ExamRegistration",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<ExamRegistrationListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateExamRegistration(ExamRegistrationModel examregistration)
        {
            examregistration.CREATEDBY = _userInfo.UserId;
            examregistration.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(examregistration, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(ExamRegistrationSQLQuery.Create, examregistration);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create ExamRegistration" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateExamRegistration(ExamRegistrationModel examregistration)
        {
            examregistration.MODIFIEDBY = _userInfo.UserId;
            examregistration.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(ExamRegistrationSQLQuery.GetById, "ExamRegistration", userPlantId), new { Id = examregistration.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(examregistration, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(ExamRegistrationSQLQuery.Update, examregistration);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = examregistration.ID,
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

        public async Task<bool> DeleteExamRegistration(Int32 examregistration)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(ExamRegistrationSQLQuery.Delete, "", userPlantId) : ExamRegistrationSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = examregistration, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for ExamRegistrationForm
        public async Task<CreationResponseModel<Int32>> CreateExamRegistrationForm(ExamRegistrationModel examregistration)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(examregistration, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(ExamRegistrationSQLQuery.CreateExamRegistrationForm, examregistration);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateExamRegistrationForm(ExamRegistrationModel examregistration)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(ExamRegistrationSQLQuery.GetById, "ExamRegistration", userPlantId), new { Id = examregistration.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(examregistration, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(ExamRegistrationSQLQuery.UpdateExamRegistrationForm, examregistration);
             return new CreationResponseModel<Int32>{Id=examregistration.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<ExamRegistrationReferenceResponse>> GetExamRegistrationAllControlReferencesAsync(Int32 examregistrationId)
         {
             using var connection = _context.CreateConnection();
             var response = new ExamRegistrationReferenceResponse
             {
                ExamRegistrationId = examregistrationId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("ExamRegistration","ExamCenterId","ExamRegistration","PlantId","Assigned Exam Hall (Cascades by Campus)","ExamRegistrationForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @examregistrationId";

               var values = (await connection.QueryAsync<string>(sql, new { examregistrationId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @examregistrationId";

               var values = (await connection.QueryAsync<string>(sql, new { examregistrationId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<ExamRegistrationReferenceResponse> { response };
         }
         private static void InitResponseBuckets(ExamRegistrationReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<ExamRegistrationReferenceResponse>> GetExamRegistrationReferencesAsync(Int32 examregistrationId)
        {
            var allResponses = new List<ExamRegistrationReferenceResponse>();

            var checkboxResponses = await GetExamRegistrationAllControlReferencesAsync(examregistrationId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetExamRegistrationAllControlReferencesAsync(examregistrationId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
