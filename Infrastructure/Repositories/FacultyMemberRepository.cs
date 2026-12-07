using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.FacultyMember;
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
using Application.Modules.FacultyMember.Queries;
using Entities.Models.Auth;

using DTOs.FacultyMember.List;
using Services.Helper;
namespace Repositories
{
    public class FacultyMemberRepository(DbContext context, UserInfo userInfo) : IFacultyMember
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region FacultyMember_AssignedSubjects Mapping Methods

        public async Task DeleteFacultyMember_AssignedSubjectsMappingsByFacultyMemberId(Int32 facultymemberId)
        {
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(FacultyMemberSQLQuery.DeleteFacultyMember_AssignedSubjectsMappingsByFacultyMemberId, new { FacultyMemberID = facultymemberId });
        }

        public async Task SaveFacultyMember_AssignedSubjectsMappings(List<FacultyMember_AssignedSubjectsModel> mappings)
        {
            if (mappings == null || !mappings.Any()) return;
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(FacultyMemberSQLQuery.InsertFacultyMember_AssignedSubjectsMappings, mappings);
        }

        #endregion


        #region GET

        public async Task<FacultyMemberModel?> GetFacultyMemberById(Int32  facultymember)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(FacultyMemberSQLQuery.GetById, "FacultyMember", userPlantId) : FacultyMemberSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<FacultyMemberModel?>(sqlById, new { Id = facultymember, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<FacultyMemberModel>> GetAllFacultyMember()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(FacultyMemberSQLQuery.Get, "FacultyMember", userPlantId) : FacultyMemberSQLQuery.Get;
               var result= await connection.QueryAsync<FacultyMemberModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetFacultyMember(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "FacultyMember.Id",
                ["PlantId_Campus"] = "Campus_alias1.CampusName",
                ["DepartmentId_Department"] = "Department_alias2.DepartmentName",
                ["DesignationId_Designation"] = "Designation_alias3.DesignationTitle",
                ["AssignedSubjects_AcademicSubject"] = "AssignedSubjects_t_values.AssignedSubjects_t",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[FacultyMember].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                FacultyMemberSQLQuery.BaseQuery,
                FacultyMemberSQLQuery.CountQuery,
                orderBy: "FacultyMember.Id",
                tableAlias: "FacultyMember",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<FacultyMemberModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetFacultyMember_FacultyMemberListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "FacultyMember.Id",
                ["PlantId_Campus"] = "Campus_alias1.CampusName",
                ["DepartmentId_Department"] = "Department_alias2.DepartmentName",
                ["DesignationId_Designation"] = "Designation_alias3.DesignationTitle",
                ["AssignedSubjects_AcademicSubject"] = "AssignedSubjects_t_values.AssignedSubjects_t",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[FacultyMember].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                FacultyMemberSQLQuery.BaseQuery_FacultyMemberListProfile,
                FacultyMemberSQLQuery.CountQuery_FacultyMemberListProfile,
                orderBy: "FacultyMember.Id",
                tableAlias: "FacultyMember",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<FacultyMemberListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateFacultyMember(FacultyMemberModel facultymember)
        {
            facultymember.CREATEDBY = _userInfo.UserId;
            facultymember.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(facultymember, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(FacultyMemberSQLQuery.Create, facultymember);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create FacultyMember" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateFacultyMember(FacultyMemberModel facultymember)
        {
            facultymember.MODIFIEDBY = _userInfo.UserId;
            facultymember.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(FacultyMemberSQLQuery.GetById, "FacultyMember", userPlantId), new { Id = facultymember.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(facultymember, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(FacultyMemberSQLQuery.Update, facultymember);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = facultymember.ID,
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

        public async Task<bool> DeleteFacultyMember(Int32 facultymember)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(FacultyMemberSQLQuery.Delete, "", userPlantId) : FacultyMemberSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = facultymember, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for FacultyMemberForm
        public async Task<CreationResponseModel<Int32>> CreateFacultyMemberForm(FacultyMemberModel facultymember)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(facultymember, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(FacultyMemberSQLQuery.CreateFacultyMemberForm, facultymember);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateFacultyMemberForm(FacultyMemberModel facultymember)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(FacultyMemberSQLQuery.GetById, "FacultyMember", userPlantId), new { Id = facultymember.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(facultymember, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(FacultyMemberSQLQuery.UpdateFacultyMemberForm, facultymember);
             return new CreationResponseModel<Int32>{Id=facultymember.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<FacultyMemberReferenceResponse>> GetFacultyMemberAllControlReferencesAsync(Int32 facultymemberId)
         {
             using var connection = _context.CreateConnection();
             var response = new FacultyMemberReferenceResponse
             {
                FacultyMemberId = facultymemberId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("ClassTimetable","FacultyId","FacultyMember","FullName","Assigned Faculty","ClassTimetableForm"),
               ("AttendanceRecord","FacultyId","FacultyMember","FullName","Faculty","AttendanceRecordForm"),
               ("ResearchProject","PrincipalInvestigatorId","FacultyMember","FullName","Principal Investigator (PI)","ResearchProjectForm"),
               ("ResearchPublication","FacultyId","FacultyMember","FullName","Lead Author (Faculty)","ResearchPublicationForm"),
               ("LmsCourseContent","FacultyId","FacultyMember","FullName","Instructor","LmsCourseContentForm"),
               ("EmployeePayroll","FacultyOrStaffId","FacultyMember","FullName","Faculty / Staff Member","EmployeePayrollForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @facultymemberId";

               var values = (await connection.QueryAsync<string>(sql, new { facultymemberId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @facultymemberId";

               var values = (await connection.QueryAsync<string>(sql, new { facultymemberId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<FacultyMemberReferenceResponse> { response };
         }
         private static void InitResponseBuckets(FacultyMemberReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<FacultyMemberReferenceResponse>> GetFacultyMemberReferencesAsync(Int32 facultymemberId)
        {
            var allResponses = new List<FacultyMemberReferenceResponse>();

            var checkboxResponses = await GetFacultyMemberAllControlReferencesAsync(facultymemberId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetFacultyMemberAllControlReferencesAsync(facultymemberId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
