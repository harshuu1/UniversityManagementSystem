using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.AcademicProgram;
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
using Application.Modules.AcademicProgram.Queries;
using Entities.Models.Auth;

using DTOs.AcademicProgram.List;
using Services.Helper;
namespace Repositories
{
    public class AcademicProgramRepository(DbContext context, UserInfo userInfo) : IAcademicProgram
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<AcademicProgramModel?> GetAcademicProgramById(Int32  academicprogram)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<AcademicProgramModel?>(AcademicProgramSQLQuery.GetById, new { Id = academicprogram });


                return result;
        }
        public async Task<List<AcademicProgramModel>> GetAllAcademicProgram()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<AcademicProgramModel>(AcademicProgramSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetAcademicProgram(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "AcademicProgram.Id",
                ["DepartmentId_Department"] = "Department_alias1.DepartmentName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                AcademicProgramSQLQuery.BaseQuery,
                AcademicProgramSQLQuery.CountQuery,
                orderBy: "AcademicProgram.Id",
                tableAlias: "AcademicProgram",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<AcademicProgramModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetAcademicProgram_AcademicProgramListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "AcademicProgram.Id",
                ["DepartmentId_Department"] = "Department_alias1.DepartmentName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                AcademicProgramSQLQuery.BaseQuery_AcademicProgramListProfile,
                AcademicProgramSQLQuery.CountQuery_AcademicProgramListProfile,
                orderBy: "AcademicProgram.Id",
                tableAlias: "AcademicProgram",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<AcademicProgramListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateAcademicProgram(AcademicProgramModel academicprogram)
        {
            academicprogram.CREATEDBY = _userInfo.UserId;
            academicprogram.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(AcademicProgramSQLQuery.Create, academicprogram);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create AcademicProgram" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateAcademicProgram(AcademicProgramModel academicprogram)
        {
            academicprogram.MODIFIEDBY = _userInfo.UserId;
            academicprogram.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(AcademicProgramSQLQuery.Update, academicprogram);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = academicprogram.ID,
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

        public async Task<bool> DeleteAcademicProgram(Int32 academicprogram)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(AcademicProgramSQLQuery.Delete, new { Id = academicprogram });
            return rows > 0;
        }

        #endregion

        #region Post & Put for AcademicProgramForm
        public async Task<CreationResponseModel<Int32>> CreateAcademicProgramForm(AcademicProgramModel academicprogram)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(AcademicProgramSQLQuery.CreateAcademicProgramForm, academicprogram);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateAcademicProgramForm(AcademicProgramModel academicprogram)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(AcademicProgramSQLQuery.UpdateAcademicProgramForm, academicprogram);
             return new CreationResponseModel<Int32>{Id=academicprogram.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<AcademicProgramReferenceResponse>> GetAcademicProgramAllControlReferencesAsync(Int32 academicprogramId)
         {
             using var connection = _context.CreateConnection();
             var response = new AcademicProgramReferenceResponse
             {
                AcademicProgramId = academicprogramId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("AdmissionSession","ProgramId","AcademicProgram","ProgramName","Program","AdmissionSessionForm"),
               ("AdmissionApplication","ProgramId","AcademicProgram","ProgramName","Applied Program","AdmissionApplicationForm"),
               ("StudentProfile","ProgramId","AcademicProgram","ProgramName","Program (Cascades by Dept)","StudentProfileForm"),
               ("Curriculum","ProgramId","AcademicProgram","ProgramName","Academic Program","CurriculumForm"),
               ("ClassTimetable","ProgramId","AcademicProgram","ProgramName","Program","ClassTimetableForm"),
               ("FeeStructure","ProgramId","AcademicProgram","ProgramName","Program","FeeStructureForm"),
               ("AlumniProfile","ProgramId","AcademicProgram","ProgramName","Graduated Program","AlumniProfileForm"),
               ("StudentProfile","ProgramId","AcademicProgram","DepartmentId","Program (Cascades by Dept)","StudentProfileForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
                   ("PlacementDrive_EligiblePrograms","AcademicProgram","academicprogramId","PlacementDrive","ProgramName","Eligible Degree Programs","EligiblePrograms","ID","PlacementDriveForm"),
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @academicprogramId";

               var values = (await connection.QueryAsync<string>(sql, new { academicprogramId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @academicprogramId";

               var values = (await connection.QueryAsync<string>(sql, new { academicprogramId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<AcademicProgramReferenceResponse> { response };
         }
         private static void InitResponseBuckets(AcademicProgramReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<AcademicProgramReferenceResponse>> GetAcademicProgramReferencesAsync(Int32 academicprogramId)
        {
            var allResponses = new List<AcademicProgramReferenceResponse>();

            var checkboxResponses = await GetAcademicProgramAllControlReferencesAsync(academicprogramId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetAcademicProgramAllControlReferencesAsync(academicprogramId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
