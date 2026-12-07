using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.AcademicSubject;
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
using Application.Modules.AcademicSubject.Queries;
using Entities.Models.Auth;

using DTOs.AcademicSubject.List;
using Services.Helper;
namespace Repositories
{
    public class AcademicSubjectRepository(DbContext context, UserInfo userInfo) : IAcademicSubject
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<AcademicSubjectModel?> GetAcademicSubjectById(Int32  academicsubject)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<AcademicSubjectModel?>(AcademicSubjectSQLQuery.GetById, new { Id = academicsubject });


                return result;
        }
        public async Task<List<AcademicSubjectModel>> GetAllAcademicSubject()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<AcademicSubjectModel>(AcademicSubjectSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetAcademicSubject(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "AcademicSubject.Id",
                ["DepartmentId_Department"] = "Department_alias1.DepartmentName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                AcademicSubjectSQLQuery.BaseQuery,
                AcademicSubjectSQLQuery.CountQuery,
                orderBy: "AcademicSubject.Id",
                tableAlias: "AcademicSubject",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<AcademicSubjectModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetAcademicSubject_AcademicSubjectListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "AcademicSubject.Id",
                ["DepartmentId_Department"] = "Department_alias1.DepartmentName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                AcademicSubjectSQLQuery.BaseQuery_AcademicSubjectListProfile,
                AcademicSubjectSQLQuery.CountQuery_AcademicSubjectListProfile,
                orderBy: "AcademicSubject.Id",
                tableAlias: "AcademicSubject",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<AcademicSubjectListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateAcademicSubject(AcademicSubjectModel academicsubject)
        {
            academicsubject.CREATEDBY = _userInfo.UserId;
            academicsubject.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(AcademicSubjectSQLQuery.Create, academicsubject);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create AcademicSubject" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateAcademicSubject(AcademicSubjectModel academicsubject)
        {
            academicsubject.MODIFIEDBY = _userInfo.UserId;
            academicsubject.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(AcademicSubjectSQLQuery.Update, academicsubject);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = academicsubject.ID,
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

        public async Task<bool> DeleteAcademicSubject(Int32 academicsubject)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(AcademicSubjectSQLQuery.Delete, new { Id = academicsubject });
            return rows > 0;
        }

        #endregion

        #region Post & Put for AcademicSubjectForm
        public async Task<CreationResponseModel<Int32>> CreateAcademicSubjectForm(AcademicSubjectModel academicsubject)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(AcademicSubjectSQLQuery.CreateAcademicSubjectForm, academicsubject);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateAcademicSubjectForm(AcademicSubjectModel academicsubject)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(AcademicSubjectSQLQuery.UpdateAcademicSubjectForm, academicsubject);
             return new CreationResponseModel<Int32>{Id=academicsubject.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<AcademicSubjectReferenceResponse>> GetAcademicSubjectAllControlReferencesAsync(Int32 academicsubjectId)
         {
             using var connection = _context.CreateConnection();
             var response = new AcademicSubjectReferenceResponse
             {
                AcademicSubjectId = academicsubjectId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("CurriculumSubject","SubjectId","AcademicSubject","SubjectName","Academic Subject","CurriculumSubjectForm"),
               ("ClassTimetable","SubjectId","AcademicSubject","SubjectName","Subject","ClassTimetableForm"),
               ("AttendanceRecord","SubjectId","AcademicSubject","SubjectName","Subject","AttendanceRecordForm"),
               ("ExamMarksEntry","SubjectId","AcademicSubject","SubjectName","Subject","ExamMarksEntryForm"),
               ("LmsCourseContent","SubjectId","AcademicSubject","SubjectName","Subject","LmsCourseContentForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
                   ("FacultyMember_AssignedSubjects","AcademicSubject","academicsubjectId","FacultyMember","SubjectName","Qualified Subjects (Multi-Check)","AssignedSubjects","ID","FacultyMemberForm"),
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @academicsubjectId";

               var values = (await connection.QueryAsync<string>(sql, new { academicsubjectId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @academicsubjectId";

               var values = (await connection.QueryAsync<string>(sql, new { academicsubjectId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<AcademicSubjectReferenceResponse> { response };
         }
         private static void InitResponseBuckets(AcademicSubjectReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<AcademicSubjectReferenceResponse>> GetAcademicSubjectReferencesAsync(Int32 academicsubjectId)
        {
            var allResponses = new List<AcademicSubjectReferenceResponse>();

            var checkboxResponses = await GetAcademicSubjectAllControlReferencesAsync(academicsubjectId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetAcademicSubjectAllControlReferencesAsync(academicsubjectId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
