using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.Campus;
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
using Application.Modules.Campus.Queries;
using Entities.Models.Auth;

using DTOs.Campus.List;
using Services.Helper;
namespace Repositories
{
    public class CampusRepository(DbContext context, UserInfo userInfo) : ICampus
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<CampusModel?> GetCampusById(Int32  campus)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<CampusModel?>(CampusSQLQuery.GetById, new { Id = campus });


                return result;
        }
        public async Task<List<CampusModel>> GetAllCampus()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<CampusModel>(CampusSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetCampus(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "Campus.Id",
                ["UniversityId_University"] = "University_alias1.UniversityName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                CampusSQLQuery.BaseQuery,
                CampusSQLQuery.CountQuery,
                orderBy: "Campus.Id",
                tableAlias: "Campus",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<CampusModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetCampus_CampusListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "Campus.Id",
                ["UniversityId_University"] = "University_alias1.UniversityName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                CampusSQLQuery.BaseQuery_CampusListProfile,
                CampusSQLQuery.CountQuery_CampusListProfile,
                orderBy: "Campus.Id",
                tableAlias: "Campus",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<CampusListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateCampus(CampusModel campus)
        {
            campus.CREATEDBY = _userInfo.UserId;
            campus.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(CampusSQLQuery.Create, campus);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create Campus" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateCampus(CampusModel campus)
        {
            campus.MODIFIEDBY = _userInfo.UserId;
            campus.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(CampusSQLQuery.Update, campus);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = campus.ID,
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

        public async Task<bool> DeleteCampus(Int32 campus)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(CampusSQLQuery.Delete, new { Id = campus });
            return rows > 0;
        }

        #endregion

        #region Post & Put for CampusForm
        public async Task<CreationResponseModel<Int32>> CreateCampusForm(CampusModel campus)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(CampusSQLQuery.CreateCampusForm, campus);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateCampusForm(CampusModel campus)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(CampusSQLQuery.UpdateCampusForm, campus);
             return new CreationResponseModel<Int32>{Id=campus.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<CampusReferenceResponse>> GetCampusAllControlReferencesAsync(Int32 campusId)
         {
             using var connection = _context.CreateConnection();
             var response = new CampusReferenceResponse
             {
                CampusId = campusId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("College","PlantId","Campus","CampusName","Campus (Cascades by University)","CollegeForm"),
               ("Department","PlantId","Campus","CampusName","Campus (RLS Scope)","DepartmentForm"),
               ("RoomVenue","PlantId","Campus","CampusName","Campus (RLS Scope)","RoomVenueForm"),
               ("AdmissionSession","PlantId","Campus","CampusName","Campus (RLS Scope)","AdmissionSessionForm"),
               ("AdmissionApplication","PlantId","Campus","CampusName","Campus (RLS Scope)","AdmissionApplicationForm"),
               ("StudentProfile","PlantId","Campus","CampusName","Campus (RLS Scope)","StudentProfileForm"),
               ("FacultyMember","PlantId","Campus","CampusName","Campus (RLS Scope)","FacultyMemberForm"),
               ("ClassTimetable","PlantId","Campus","CampusName","Campus (RLS Scope)","ClassTimetableForm"),
               ("AttendanceRecord","PlantId","Campus","CampusName","Campus (RLS Scope)","AttendanceRecordForm"),
               ("ExamRegistration","PlantId","Campus","CampusName","Campus (RLS Scope)","ExamRegistrationForm"),
               ("FeeInvoice","PlantId","Campus","CampusName","Campus (RLS Scope)","FeeInvoiceForm"),
               ("LibraryBook","PlantId","Campus","CampusName","Campus Library (RLS Scope)","LibraryBookForm"),
               ("HostelBuilding","PlantId","Campus","CampusName","Campus (RLS Scope)","HostelBuildingForm"),
               ("HostelRoomAllocation","PlantId","Campus","CampusName","Campus (RLS Scope)","HostelRoomAllocationForm"),
               ("IqacEvidence","PlantId","Campus","CampusName","Campus (RLS Scope)","IqacEvidenceForm"),
               ("ResearchProject","PlantId","Campus","CampusName","Campus (RLS Scope)","ResearchProjectForm"),
               ("UniversityEvent","PlantId","Campus","CampusName","Hosting Campus (RLS Scope)","UniversityEventForm"),
               ("EmployeePayroll","PlantId","Campus","CampusName","Campus (RLS Scope)","EmployeePayrollForm"),
               ("GrievanceTicket","PlantId","Campus","CampusName","Campus (RLS Scope)","GrievanceTicketForm"),
               ("DisciplinaryCase","PlantId","Campus","CampusName","Campus (RLS Scope)","DisciplinaryCaseForm"),
               ("College","PlantId","Campus","UniversityId","Campus (Cascades by University)","CollegeForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
                   ("SystemNotification_TargetCampuses","Campus","campusId","SystemNotification","CampusName","Target Campuses","TargetCampuses","ID","SystemNotificationForm"),
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @campusId";

               var values = (await connection.QueryAsync<string>(sql, new { campusId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @campusId";

               var values = (await connection.QueryAsync<string>(sql, new { campusId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<CampusReferenceResponse> { response };
         }
         private static void InitResponseBuckets(CampusReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<CampusReferenceResponse>> GetCampusReferencesAsync(Int32 campusId)
        {
            var allResponses = new List<CampusReferenceResponse>();

            var checkboxResponses = await GetCampusAllControlReferencesAsync(campusId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetCampusAllControlReferencesAsync(campusId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
