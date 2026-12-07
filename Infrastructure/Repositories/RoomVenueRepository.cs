using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.RoomVenue;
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
using Application.Modules.RoomVenue.Queries;
using Entities.Models.Auth;

using DTOs.RoomVenue.List;
using Services.Helper;
namespace Repositories
{
    public class RoomVenueRepository(DbContext context, UserInfo userInfo) : IRoomVenue
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<RoomVenueModel?> GetRoomVenueById(Int32  roomvenue)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(RoomVenueSQLQuery.GetById, "RoomVenue", userPlantId) : RoomVenueSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<RoomVenueModel?>(sqlById, new { Id = roomvenue, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<RoomVenueModel>> GetAllRoomVenue()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(RoomVenueSQLQuery.Get, "RoomVenue", userPlantId) : RoomVenueSQLQuery.Get;
               var result= await connection.QueryAsync<RoomVenueModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetRoomVenue(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "RoomVenue.Id",
                ["PlantId_Campus"] = "Campus_alias1.CampusName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[RoomVenue].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                RoomVenueSQLQuery.BaseQuery,
                RoomVenueSQLQuery.CountQuery,
                orderBy: "RoomVenue.Id",
                tableAlias: "RoomVenue",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<RoomVenueModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetRoomVenue_RoomVenueListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "RoomVenue.Id",
                ["PlantId_Campus"] = "Campus_alias1.CampusName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[RoomVenue].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                RoomVenueSQLQuery.BaseQuery_RoomVenueListProfile,
                RoomVenueSQLQuery.CountQuery_RoomVenueListProfile,
                orderBy: "RoomVenue.Id",
                tableAlias: "RoomVenue",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<RoomVenueListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateRoomVenue(RoomVenueModel roomvenue)
        {
            roomvenue.CREATEDBY = _userInfo.UserId;
            roomvenue.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(roomvenue, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(RoomVenueSQLQuery.Create, roomvenue);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create RoomVenue" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateRoomVenue(RoomVenueModel roomvenue)
        {
            roomvenue.MODIFIEDBY = _userInfo.UserId;
            roomvenue.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(RoomVenueSQLQuery.GetById, "RoomVenue", userPlantId), new { Id = roomvenue.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(roomvenue, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(RoomVenueSQLQuery.Update, roomvenue);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = roomvenue.ID,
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

        public async Task<bool> DeleteRoomVenue(Int32 roomvenue)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(RoomVenueSQLQuery.Delete, "", userPlantId) : RoomVenueSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = roomvenue, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for RoomVenueForm
        public async Task<CreationResponseModel<Int32>> CreateRoomVenueForm(RoomVenueModel roomvenue)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(roomvenue, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(RoomVenueSQLQuery.CreateRoomVenueForm, roomvenue);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateRoomVenueForm(RoomVenueModel roomvenue)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(RoomVenueSQLQuery.GetById, "RoomVenue", userPlantId), new { Id = roomvenue.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(roomvenue, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(RoomVenueSQLQuery.UpdateRoomVenueForm, roomvenue);
             return new CreationResponseModel<Int32>{Id=roomvenue.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<RoomVenueReferenceResponse>> GetRoomVenueAllControlReferencesAsync(Int32 roomvenueId)
         {
             using var connection = _context.CreateConnection();
             var response = new RoomVenueReferenceResponse
             {
                RoomVenueId = roomvenueId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("ClassTimetable","RoomVenueId","RoomVenue","RoomName","Room / Lab (Cascades by Campus)","ClassTimetableForm"),
               ("ExamRegistration","ExamCenterId","RoomVenue","RoomName","Assigned Exam Hall (Cascades by Campus)","ExamRegistrationForm"),
               ("UniversityEvent","VenueId","RoomVenue","RoomName","Venue (Cascades by Campus)","UniversityEventForm"),
               ("ClassTimetable","RoomVenueId","RoomVenue","PlantId","Room / Lab (Cascades by Campus)","ClassTimetableForm"),
               ("ExamRegistration","ExamCenterId","RoomVenue","PlantId","Assigned Exam Hall (Cascades by Campus)","ExamRegistrationForm"),
               ("UniversityEvent","VenueId","RoomVenue","PlantId","Venue (Cascades by Campus)","UniversityEventForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @roomvenueId";

               var values = (await connection.QueryAsync<string>(sql, new { roomvenueId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @roomvenueId";

               var values = (await connection.QueryAsync<string>(sql, new { roomvenueId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<RoomVenueReferenceResponse> { response };
         }
         private static void InitResponseBuckets(RoomVenueReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<RoomVenueReferenceResponse>> GetRoomVenueReferencesAsync(Int32 roomvenueId)
        {
            var allResponses = new List<RoomVenueReferenceResponse>();

            var checkboxResponses = await GetRoomVenueAllControlReferencesAsync(roomvenueId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetRoomVenueAllControlReferencesAsync(roomvenueId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
