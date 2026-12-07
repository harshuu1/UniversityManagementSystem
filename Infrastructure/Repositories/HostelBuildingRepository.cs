using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.HostelBuilding;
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
using Application.Modules.HostelBuilding.Queries;
using Entities.Models.Auth;

using DTOs.HostelBuilding.List;
using Services.Helper;
namespace Repositories
{
    public class HostelBuildingRepository(DbContext context, UserInfo userInfo) : IHostelBuilding
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<HostelBuildingModel?> GetHostelBuildingById(Int32  hostelbuilding)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(HostelBuildingSQLQuery.GetById, "HostelBuilding", userPlantId) : HostelBuildingSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<HostelBuildingModel?>(sqlById, new { Id = hostelbuilding, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<HostelBuildingModel>> GetAllHostelBuilding()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(HostelBuildingSQLQuery.Get, "HostelBuilding", userPlantId) : HostelBuildingSQLQuery.Get;
               var result= await connection.QueryAsync<HostelBuildingModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetHostelBuilding(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "HostelBuilding.Id",
                ["PlantId_Campus"] = "Campus_alias1.CampusName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[HostelBuilding].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                HostelBuildingSQLQuery.BaseQuery,
                HostelBuildingSQLQuery.CountQuery,
                orderBy: "HostelBuilding.Id",
                tableAlias: "HostelBuilding",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<HostelBuildingModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetHostelBuilding_HostelBuildingListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "HostelBuilding.Id",
                ["PlantId_Campus"] = "Campus_alias1.CampusName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[HostelBuilding].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                HostelBuildingSQLQuery.BaseQuery_HostelBuildingListProfile,
                HostelBuildingSQLQuery.CountQuery_HostelBuildingListProfile,
                orderBy: "HostelBuilding.Id",
                tableAlias: "HostelBuilding",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<HostelBuildingListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateHostelBuilding(HostelBuildingModel hostelbuilding)
        {
            hostelbuilding.CREATEDBY = _userInfo.UserId;
            hostelbuilding.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(hostelbuilding, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(HostelBuildingSQLQuery.Create, hostelbuilding);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create HostelBuilding" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateHostelBuilding(HostelBuildingModel hostelbuilding)
        {
            hostelbuilding.MODIFIEDBY = _userInfo.UserId;
            hostelbuilding.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(HostelBuildingSQLQuery.GetById, "HostelBuilding", userPlantId), new { Id = hostelbuilding.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(hostelbuilding, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(HostelBuildingSQLQuery.Update, hostelbuilding);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = hostelbuilding.ID,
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

        public async Task<bool> DeleteHostelBuilding(Int32 hostelbuilding)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(HostelBuildingSQLQuery.Delete, "", userPlantId) : HostelBuildingSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = hostelbuilding, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for HostelBuildingForm
        public async Task<CreationResponseModel<Int32>> CreateHostelBuildingForm(HostelBuildingModel hostelbuilding)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(hostelbuilding, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(HostelBuildingSQLQuery.CreateHostelBuildingForm, hostelbuilding);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateHostelBuildingForm(HostelBuildingModel hostelbuilding)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(HostelBuildingSQLQuery.GetById, "HostelBuilding", userPlantId), new { Id = hostelbuilding.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(hostelbuilding, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(HostelBuildingSQLQuery.UpdateHostelBuildingForm, hostelbuilding);
             return new CreationResponseModel<Int32>{Id=hostelbuilding.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<HostelBuildingReferenceResponse>> GetHostelBuildingAllControlReferencesAsync(Int32 hostelbuildingId)
         {
             using var connection = _context.CreateConnection();
             var response = new HostelBuildingReferenceResponse
             {
                HostelBuildingId = hostelbuildingId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("HostelRoomAllocation","HostelBuildingId","HostelBuilding","HostelName","Hostel Building (Cascades by Campus)","HostelRoomAllocationForm"),
               ("HostelRoomAllocation","HostelBuildingId","HostelBuilding","PlantId","Hostel Building (Cascades by Campus)","HostelRoomAllocationForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @hostelbuildingId";

               var values = (await connection.QueryAsync<string>(sql, new { hostelbuildingId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @hostelbuildingId";

               var values = (await connection.QueryAsync<string>(sql, new { hostelbuildingId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<HostelBuildingReferenceResponse> { response };
         }
         private static void InitResponseBuckets(HostelBuildingReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<HostelBuildingReferenceResponse>> GetHostelBuildingReferencesAsync(Int32 hostelbuildingId)
        {
            var allResponses = new List<HostelBuildingReferenceResponse>();

            var checkboxResponses = await GetHostelBuildingAllControlReferencesAsync(hostelbuildingId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetHostelBuildingAllControlReferencesAsync(hostelbuildingId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
