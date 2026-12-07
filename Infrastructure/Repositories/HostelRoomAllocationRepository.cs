using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.HostelRoomAllocation;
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
using Application.Modules.HostelRoomAllocation.Queries;
using Entities.Models.Auth;
using Entities.Models.HostelBuilding;

using DTOs.HostelRoomAllocation.List;
using Services.Helper;
namespace Repositories
{
    public class HostelRoomAllocationRepository(DbContext context, UserInfo userInfo) : IHostelRoomAllocation
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region HostelBuildingDropDown Method
        public async Task<IEnumerable<HostelBuildingModel>>  GetHostelBuildingByPlantId(Int32 PlantId)
        {

            using var connection = _context.CreateConnection();
                return await connection.QueryAsync<HostelBuildingModel>(HostelRoomAllocationSQLQuery.HostelBuildingbyCampus, new {PlantId});
        }
            #endregion

        #region GET

        public async Task<HostelRoomAllocationModel?> GetHostelRoomAllocationById(Int32  hostelroomallocation)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(HostelRoomAllocationSQLQuery.GetById, "HostelRoomAllocation", userPlantId) : HostelRoomAllocationSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<HostelRoomAllocationModel?>(sqlById, new { Id = hostelroomallocation, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<HostelRoomAllocationModel>> GetAllHostelRoomAllocation()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(HostelRoomAllocationSQLQuery.Get, "HostelRoomAllocation", userPlantId) : HostelRoomAllocationSQLQuery.Get;
               var result= await connection.QueryAsync<HostelRoomAllocationModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetHostelRoomAllocation(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "HostelRoomAllocation.Id",
                ["PlantId_Campus"] = "Campus_alias1.CampusName",
                ["HostelBuildingId_HostelBuilding"] = "HostelBuilding_alias2.HostelName",
                ["StudentId_StudentProfile"] = "StudentProfile_alias3.FullName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[HostelRoomAllocation].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                HostelRoomAllocationSQLQuery.BaseQuery,
                HostelRoomAllocationSQLQuery.CountQuery,
                orderBy: "HostelRoomAllocation.Id",
                tableAlias: "HostelRoomAllocation",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<HostelRoomAllocationModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetHostelRoomAllocation_HostelRoomAllocationListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "HostelRoomAllocation.Id",
                ["PlantId_Campus"] = "Campus_alias1.CampusName",
                ["HostelBuildingId_HostelBuilding"] = "HostelBuilding_alias2.HostelName",
                ["StudentId_StudentProfile"] = "StudentProfile_alias3.FullName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[HostelRoomAllocation].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                HostelRoomAllocationSQLQuery.BaseQuery_HostelRoomAllocationListProfile,
                HostelRoomAllocationSQLQuery.CountQuery_HostelRoomAllocationListProfile,
                orderBy: "HostelRoomAllocation.Id",
                tableAlias: "HostelRoomAllocation",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<HostelRoomAllocationListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateHostelRoomAllocation(HostelRoomAllocationModel hostelroomallocation)
        {
            hostelroomallocation.CREATEDBY = _userInfo.UserId;
            hostelroomallocation.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(hostelroomallocation, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(HostelRoomAllocationSQLQuery.Create, hostelroomallocation);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create HostelRoomAllocation" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateHostelRoomAllocation(HostelRoomAllocationModel hostelroomallocation)
        {
            hostelroomallocation.MODIFIEDBY = _userInfo.UserId;
            hostelroomallocation.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(HostelRoomAllocationSQLQuery.GetById, "HostelRoomAllocation", userPlantId), new { Id = hostelroomallocation.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(hostelroomallocation, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(HostelRoomAllocationSQLQuery.Update, hostelroomallocation);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = hostelroomallocation.ID,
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

        public async Task<bool> DeleteHostelRoomAllocation(Int32 hostelroomallocation)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(HostelRoomAllocationSQLQuery.Delete, "", userPlantId) : HostelRoomAllocationSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = hostelroomallocation, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for HostelRoomAllocationForm
        public async Task<CreationResponseModel<Int32>> CreateHostelRoomAllocationForm(HostelRoomAllocationModel hostelroomallocation)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(hostelroomallocation, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(HostelRoomAllocationSQLQuery.CreateHostelRoomAllocationForm, hostelroomallocation);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateHostelRoomAllocationForm(HostelRoomAllocationModel hostelroomallocation)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(HostelRoomAllocationSQLQuery.GetById, "HostelRoomAllocation", userPlantId), new { Id = hostelroomallocation.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(hostelroomallocation, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(HostelRoomAllocationSQLQuery.UpdateHostelRoomAllocationForm, hostelroomallocation);
             return new CreationResponseModel<Int32>{Id=hostelroomallocation.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<HostelRoomAllocationReferenceResponse>> GetHostelRoomAllocationAllControlReferencesAsync(Int32 hostelroomallocationId)
         {
             using var connection = _context.CreateConnection();
             var response = new HostelRoomAllocationReferenceResponse
             {
                HostelRoomAllocationId = hostelroomallocationId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("HostelRoomAllocation","HostelBuildingId","HostelRoomAllocation","PlantId","Hostel Building (Cascades by Campus)","HostelRoomAllocationForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @hostelroomallocationId";

               var values = (await connection.QueryAsync<string>(sql, new { hostelroomallocationId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @hostelroomallocationId";

               var values = (await connection.QueryAsync<string>(sql, new { hostelroomallocationId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<HostelRoomAllocationReferenceResponse> { response };
         }
         private static void InitResponseBuckets(HostelRoomAllocationReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<HostelRoomAllocationReferenceResponse>> GetHostelRoomAllocationReferencesAsync(Int32 hostelroomallocationId)
        {
            var allResponses = new List<HostelRoomAllocationReferenceResponse>();

            var checkboxResponses = await GetHostelRoomAllocationAllControlReferencesAsync(hostelroomallocationId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetHostelRoomAllocationAllControlReferencesAsync(hostelroomallocationId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
