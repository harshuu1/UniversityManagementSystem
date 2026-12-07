using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.ClassTimetable;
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
using Application.Modules.ClassTimetable.Queries;
using Entities.Models.Auth;
using Entities.Models.RoomVenue;

using DTOs.ClassTimetable.List;
using Services.Helper;
namespace Repositories
{
    public class ClassTimetableRepository(DbContext context, UserInfo userInfo) : IClassTimetable
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region RoomVenueDropDown Method
        public async Task<IEnumerable<RoomVenueModel>>  GetRoomVenueByPlantId(Int32 PlantId)
        {

            using var connection = _context.CreateConnection();
                return await connection.QueryAsync<RoomVenueModel>(ClassTimetableSQLQuery.RoomVenuebyCampus, new {PlantId});
        }
            #endregion

        #region GET

        public async Task<ClassTimetableModel?> GetClassTimetableById(Int32  classtimetable)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(ClassTimetableSQLQuery.GetById, "ClassTimetable", userPlantId) : ClassTimetableSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<ClassTimetableModel?>(sqlById, new { Id = classtimetable, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<ClassTimetableModel>> GetAllClassTimetable()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(ClassTimetableSQLQuery.Get, "ClassTimetable", userPlantId) : ClassTimetableSQLQuery.Get;
               var result= await connection.QueryAsync<ClassTimetableModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetClassTimetable(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ClassTimetable.Id",
                ["PlantId_Campus"] = "Campus_alias1.CampusName",
                ["AcademicSessionId_AcademicSession"] = "AcademicSession_alias2.SessionName",
                ["ProgramId_AcademicProgram"] = "AcademicProgram_alias3.ProgramName",
                ["SubjectId_AcademicSubject"] = "AcademicSubject_alias4.SubjectName",
                ["FacultyId_FacultyMember"] = "FacultyMember_alias5.FullName",
                ["RoomVenueId_RoomVenue"] = "RoomVenue_alias6.RoomName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[ClassTimetable].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ClassTimetableSQLQuery.BaseQuery,
                ClassTimetableSQLQuery.CountQuery,
                orderBy: "ClassTimetable.Id",
                tableAlias: "ClassTimetable",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<ClassTimetableModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetClassTimetable_ClassTimetableListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ClassTimetable.Id",
                ["PlantId_Campus"] = "Campus_alias1.CampusName",
                ["AcademicSessionId_AcademicSession"] = "AcademicSession_alias2.SessionName",
                ["ProgramId_AcademicProgram"] = "AcademicProgram_alias3.ProgramName",
                ["SubjectId_AcademicSubject"] = "AcademicSubject_alias4.SubjectName",
                ["FacultyId_FacultyMember"] = "FacultyMember_alias5.FullName",
                ["RoomVenueId_RoomVenue"] = "RoomVenue_alias6.RoomName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[ClassTimetable].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ClassTimetableSQLQuery.BaseQuery_ClassTimetableListProfile,
                ClassTimetableSQLQuery.CountQuery_ClassTimetableListProfile,
                orderBy: "ClassTimetable.Id",
                tableAlias: "ClassTimetable",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<ClassTimetableListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateClassTimetable(ClassTimetableModel classtimetable)
        {
            classtimetable.CREATEDBY = _userInfo.UserId;
            classtimetable.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(classtimetable, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(ClassTimetableSQLQuery.Create, classtimetable);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create ClassTimetable" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateClassTimetable(ClassTimetableModel classtimetable)
        {
            classtimetable.MODIFIEDBY = _userInfo.UserId;
            classtimetable.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(ClassTimetableSQLQuery.GetById, "ClassTimetable", userPlantId), new { Id = classtimetable.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(classtimetable, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(ClassTimetableSQLQuery.Update, classtimetable);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = classtimetable.ID,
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

        public async Task<bool> DeleteClassTimetable(Int32 classtimetable)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(ClassTimetableSQLQuery.Delete, "", userPlantId) : ClassTimetableSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = classtimetable, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for ClassTimetableForm
        public async Task<CreationResponseModel<Int32>> CreateClassTimetableForm(ClassTimetableModel classtimetable)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(classtimetable, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(ClassTimetableSQLQuery.CreateClassTimetableForm, classtimetable);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateClassTimetableForm(ClassTimetableModel classtimetable)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(ClassTimetableSQLQuery.GetById, "ClassTimetable", userPlantId), new { Id = classtimetable.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(classtimetable, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(ClassTimetableSQLQuery.UpdateClassTimetableForm, classtimetable);
             return new CreationResponseModel<Int32>{Id=classtimetable.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<ClassTimetableReferenceResponse>> GetClassTimetableAllControlReferencesAsync(Int32 classtimetableId)
         {
             using var connection = _context.CreateConnection();
             var response = new ClassTimetableReferenceResponse
             {
                ClassTimetableId = classtimetableId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("ClassTimetable","RoomVenueId","ClassTimetable","PlantId","Room / Lab (Cascades by Campus)","ClassTimetableForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @classtimetableId";

               var values = (await connection.QueryAsync<string>(sql, new { classtimetableId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @classtimetableId";

               var values = (await connection.QueryAsync<string>(sql, new { classtimetableId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<ClassTimetableReferenceResponse> { response };
         }
         private static void InitResponseBuckets(ClassTimetableReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<ClassTimetableReferenceResponse>> GetClassTimetableReferencesAsync(Int32 classtimetableId)
        {
            var allResponses = new List<ClassTimetableReferenceResponse>();

            var checkboxResponses = await GetClassTimetableAllControlReferencesAsync(classtimetableId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetClassTimetableAllControlReferencesAsync(classtimetableId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
