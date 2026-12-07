using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.StudentProfile;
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
using Application.Modules.StudentProfile.Queries;
using Entities.Models.Auth;
using Entities.Models.Department;
using Entities.Models.AcademicProgram;

using DTOs.StudentProfile.List;
using Services.Helper;
namespace Repositories
{
    public class StudentProfileRepository(DbContext context, UserInfo userInfo) : IStudentProfile
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region DepartmentDropDown Method
        public async Task<IEnumerable<DepartmentModel>>  GetDepartmentByPlantId(Int32 PlantId)
        {

            using var connection = _context.CreateConnection();
                return await connection.QueryAsync<DepartmentModel>(StudentProfileSQLQuery.DepartmentbyCampus, new {PlantId});
        }
            #endregion

        #region AcademicProgramDropDown Method
        public async Task<IEnumerable<AcademicProgramModel>>  GetAcademicProgramByDepartmentId(Int32 DepartmentId)
        {

            using var connection = _context.CreateConnection();
                return await connection.QueryAsync<AcademicProgramModel>(StudentProfileSQLQuery.AcademicProgrambyDepartment, new {DepartmentId});
        }
            #endregion

        #region GET

        public async Task<StudentProfileModel?> GetStudentProfileById(Int32  studentprofile)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(StudentProfileSQLQuery.GetById, "StudentProfile", userPlantId) : StudentProfileSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<StudentProfileModel?>(sqlById, new { Id = studentprofile, UserPlantId = userPlantId });

                  if (result.Studentphoto != null && result.Studentphoto.Length > 0)
                  {
                      result.StudentphotoImageBase64 = "data:image/jpeg;base64," + Convert.ToBase64String(result.Studentphoto);
                  }

                return result;
        }
        public async Task<List<StudentProfileModel>> GetAllStudentProfile()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(StudentProfileSQLQuery.Get, "StudentProfile", userPlantId) : StudentProfileSQLQuery.Get;
               var result= await connection.QueryAsync<StudentProfileModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetStudentProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "StudentProfile.Id",
                ["PlantId_Campus"] = "Campus_alias1.CampusName",
                ["DepartmentId_Department"] = "Department_alias2.DepartmentName",
                ["ProgramId_AcademicProgram"] = "AcademicProgram_alias3.ProgramName",
                ["AdmissionSessionId_AcademicSession"] = "AcademicSession_alias4.SessionName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[StudentProfile].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                StudentProfileSQLQuery.BaseQuery,
                StudentProfileSQLQuery.CountQuery,
                orderBy: "StudentProfile.Id",
                tableAlias: "StudentProfile",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<StudentProfileModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetStudentProfile_StudentProfileListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "StudentProfile.Id",
                ["PlantId_Campus"] = "Campus_alias1.CampusName",
                ["DepartmentId_Department"] = "Department_alias2.DepartmentName",
                ["ProgramId_AcademicProgram"] = "AcademicProgram_alias3.ProgramName",
                ["AdmissionSessionId_AcademicSession"] = "AcademicSession_alias4.SessionName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[StudentProfile].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                StudentProfileSQLQuery.BaseQuery_StudentProfileListProfile,
                StudentProfileSQLQuery.CountQuery_StudentProfileListProfile,
                orderBy: "StudentProfile.Id",
                tableAlias: "StudentProfile",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<StudentProfileListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateStudentProfile(StudentProfileModel studentprofile)
        {
            studentprofile.CREATEDBY = _userInfo.UserId;
            studentprofile.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(studentprofile, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(StudentProfileSQLQuery.Create, studentprofile);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create StudentProfile" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateStudentProfile(StudentProfileModel studentprofile)
        {
            studentprofile.MODIFIEDBY = _userInfo.UserId;
            studentprofile.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(StudentProfileSQLQuery.GetById, "StudentProfile", userPlantId), new { Id = studentprofile.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(studentprofile, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(StudentProfileSQLQuery.Update, studentprofile);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = studentprofile.ID,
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

        public async Task<bool> DeleteStudentProfile(Int32 studentprofile)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(StudentProfileSQLQuery.Delete, "", userPlantId) : StudentProfileSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = studentprofile, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for StudentProfileForm
        public async Task<CreationResponseModel<Int32>> CreateStudentProfileForm(StudentProfileModel studentprofile)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(studentprofile, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(StudentProfileSQLQuery.CreateStudentProfileForm, studentprofile);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateStudentProfileForm(StudentProfileModel studentprofile)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(StudentProfileSQLQuery.GetById, "StudentProfile", userPlantId), new { Id = studentprofile.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(studentprofile, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(StudentProfileSQLQuery.UpdateStudentProfileForm, studentprofile);
             return new CreationResponseModel<Int32>{Id=studentprofile.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<StudentProfileReferenceResponse>> GetStudentProfileAllControlReferencesAsync(Int32 studentprofileId)
         {
             using var connection = _context.CreateConnection();
             var response = new StudentProfileReferenceResponse
             {
                StudentProfileId = studentprofileId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("StudentAcademicHistory","StudentId","StudentProfile","StudentIdCode","Student","StudentAcademicHistoryForm"),
               ("StudentDocument","StudentId","StudentProfile","StudentIdCode","Student","StudentDocumentForm"),
               ("AttendanceRecord","StudentId","StudentProfile","FullName","Student","AttendanceRecordForm"),
               ("ExamRegistration","StudentId","StudentProfile","FullName","Registered Student","ExamRegistrationForm"),
               ("ExamMarksEntry","StudentId","StudentProfile","FullName","Student","ExamMarksEntryForm"),
               ("ExamResultRecord","StudentId","StudentProfile","FullName","Student","ExamResultRecordForm"),
               ("TranscriptCertificate","StudentId","StudentProfile","FullName","Student","TranscriptCertificateForm"),
               ("FeeInvoice","StudentId","StudentProfile","FullName","Student","FeeInvoiceForm"),
               ("PaymentCollection","StudentId","StudentProfile","FullName","Student","PaymentCollectionForm"),
               ("ScholarshipAward","StudentId","StudentProfile","FullName","Student","ScholarshipAwardForm"),
               ("LibraryCirculation","StudentId","StudentProfile","FullName","Borrower Student","LibraryCirculationForm"),
               ("HostelRoomAllocation","StudentId","StudentProfile","FullName","Resident Student","HostelRoomAllocationForm"),
               ("TransportPass","StudentId","StudentProfile","FullName","Student","TransportPassForm"),
               ("PlacementOffer","StudentId","StudentProfile","FullName","Selected Student","PlacementOfferForm"),
               ("LmsAssignmentSubmission","StudentId","StudentProfile","FullName","Student","LmsAssignmentSubmissionForm"),
               ("GrievanceTicket","StudentId","StudentProfile","FullName","Reporting Student","GrievanceTicketForm"),
               ("DisciplinaryCase","StudentId","StudentProfile","FullName","Student","DisciplinaryCaseForm"),
               ("StudentProfile","DepartmentId","StudentProfile","PlantId","Department (Cascades by Campus)","StudentProfileForm"),
               ("StudentProfile","ProgramId","StudentProfile","DepartmentId","Program (Cascades by Dept)","StudentProfileForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @studentprofileId";

               var values = (await connection.QueryAsync<string>(sql, new { studentprofileId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @studentprofileId";

               var values = (await connection.QueryAsync<string>(sql, new { studentprofileId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<StudentProfileReferenceResponse> { response };
         }
         private static void InitResponseBuckets(StudentProfileReferenceResponse response,string formName,string uiLabel)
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
        private async Task<IEnumerable<StudentProfileReferenceResponse>> GetStudentProfileDocumentReferencesAsync(Int32 studentprofileId)
        {
            using var connection = _context.CreateConnection();

            var response = new StudentProfileReferenceResponse()
            {
                StudentProfileId = studentprofileId,
                ChildTableNames = new List<string>(),
                NamesByTable = new Dictionary<string, List<string>>(),
                MoreCountByTable = new Dictionary<string, int>(),
                DocumentName = new List<string>()
            };

            var childTableMappings = new List<(string TableName, string ForeignKey, string FormName)>
            {
                ("StudentProfileFormDocument", "StudentProfileFormId", "StudentProfileFormDocument")
            };
            foreach (var map in childTableMappings)
            {
                var sql = $@"
                SELECT D.Name
                FROM [app].{map.TableName} CT
                INNER JOIN [admin].Documents D ON D.Id = CT.DocumentID
                WHERE CT.{map.ForeignKey} = @studentprofileId";
            var refs = (await connection.QueryAsync<string>(sql, new { studentprofileId })).ToList();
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

            return new List<StudentProfileReferenceResponse> { response };
        }
        public async Task<IEnumerable<StudentProfileReferenceResponse>> GetStudentProfileReferencesAsync(Int32 studentprofileId)
        {
            var allResponses = new List<StudentProfileReferenceResponse>();

            var checkboxResponses = await GetStudentProfileAllControlReferencesAsync(studentprofileId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetStudentProfileAllControlReferencesAsync(studentprofileId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            var documentResponses = await GetStudentProfileDocumentReferencesAsync(studentprofileId);
            if (documentResponses != null && documentResponses.Any())
            allResponses.AddRange(documentResponses);

            return allResponses;
        }

        #endregion

    }
}
