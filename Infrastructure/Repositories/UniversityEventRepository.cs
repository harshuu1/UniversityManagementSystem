using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.UniversityEvent;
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
using Application.Modules.UniversityEvent.Queries;
using Entities.Models.Auth;
using Entities.Models.RoomVenue;

using DTOs.UniversityEvent.List;
using Services.Helper;
namespace Repositories
{
    public class UniversityEventRepository(DbContext context, UserInfo userInfo) : IUniversityEvent
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region RoomVenueDropDown Method
        public async Task<IEnumerable<RoomVenueModel>>  GetRoomVenueByPlantId(Int32 PlantId)
        {

            using var connection = _context.CreateConnection();
                return await connection.QueryAsync<RoomVenueModel>(UniversityEventSQLQuery.RoomVenuebyCampus, new {PlantId});
        }
            #endregion

        #region GET

        public async Task<UniversityEventModel?> GetUniversityEventById(Int32  universityevent)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(UniversityEventSQLQuery.GetById, "UniversityEvent", userPlantId) : UniversityEventSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<UniversityEventModel?>(sqlById, new { Id = universityevent, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<UniversityEventModel>> GetAllUniversityEvent()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(UniversityEventSQLQuery.Get, "UniversityEvent", userPlantId) : UniversityEventSQLQuery.Get;
               var result= await connection.QueryAsync<UniversityEventModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetUniversityEvent(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "UniversityEvent.Id",
                ["PlantId_Campus"] = "Campus_alias1.CampusName",
                ["VenueId_RoomVenue"] = "RoomVenue_alias2.RoomName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[UniversityEvent].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                UniversityEventSQLQuery.BaseQuery,
                UniversityEventSQLQuery.CountQuery,
                orderBy: "UniversityEvent.Id",
                tableAlias: "UniversityEvent",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<UniversityEventModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetUniversityEvent_UniversityEventListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "UniversityEvent.Id",
                ["PlantId_Campus"] = "Campus_alias1.CampusName",
                ["VenueId_RoomVenue"] = "RoomVenue_alias2.RoomName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[UniversityEvent].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                UniversityEventSQLQuery.BaseQuery_UniversityEventListProfile,
                UniversityEventSQLQuery.CountQuery_UniversityEventListProfile,
                orderBy: "UniversityEvent.Id",
                tableAlias: "UniversityEvent",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<UniversityEventListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateUniversityEvent(UniversityEventModel universityevent)
        {
            universityevent.CREATEDBY = _userInfo.UserId;
            universityevent.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(universityevent, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(UniversityEventSQLQuery.Create, universityevent);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create UniversityEvent" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateUniversityEvent(UniversityEventModel universityevent)
        {
            universityevent.MODIFIEDBY = _userInfo.UserId;
            universityevent.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(UniversityEventSQLQuery.GetById, "UniversityEvent", userPlantId), new { Id = universityevent.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(universityevent, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(UniversityEventSQLQuery.Update, universityevent);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = universityevent.ID,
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

        public async Task<bool> DeleteUniversityEvent(Int32 universityevent)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(UniversityEventSQLQuery.Delete, "", userPlantId) : UniversityEventSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = universityevent, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for UniversityEventForm
        public async Task<CreationResponseModel<Int32>> CreateUniversityEventForm(UniversityEventModel universityevent)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(universityevent, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(UniversityEventSQLQuery.CreateUniversityEventForm, universityevent);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateUniversityEventForm(UniversityEventModel universityevent)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(UniversityEventSQLQuery.GetById, "UniversityEvent", userPlantId), new { Id = universityevent.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(universityevent, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(UniversityEventSQLQuery.UpdateUniversityEventForm, universityevent);
             return new CreationResponseModel<Int32>{Id=universityevent.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<UniversityEventReferenceResponse>> GetUniversityEventAllControlReferencesAsync(Int32 universityeventId)
         {
             using var connection = _context.CreateConnection();
             var response = new UniversityEventReferenceResponse
             {
                UniversityEventId = universityeventId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("UniversityEvent","VenueId","UniversityEvent","PlantId","Venue (Cascades by Campus)","UniversityEventForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @universityeventId";

               var values = (await connection.QueryAsync<string>(sql, new { universityeventId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @universityeventId";

               var values = (await connection.QueryAsync<string>(sql, new { universityeventId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<UniversityEventReferenceResponse> { response };
         }
         private static void InitResponseBuckets(UniversityEventReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<UniversityEventReferenceResponse>> GetUniversityEventReferencesAsync(Int32 universityeventId)
        {
            var allResponses = new List<UniversityEventReferenceResponse>();

            var checkboxResponses = await GetUniversityEventAllControlReferencesAsync(universityeventId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetUniversityEventAllControlReferencesAsync(universityeventId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
