using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.AcademicSession;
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
using Application.Modules.AcademicSession.Queries;
using Entities.Models.Auth;

using DTOs.AcademicSession.List;
using Services.Helper;
namespace Repositories
{
    public class AcademicSessionRepository(DbContext context, UserInfo userInfo) : IAcademicSession
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<AcademicSessionModel?> GetAcademicSessionById(Int32  academicsession)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<AcademicSessionModel?>(AcademicSessionSQLQuery.GetById, new { Id = academicsession });


                return result;
        }
        public async Task<List<AcademicSessionModel>> GetAllAcademicSession()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<AcademicSessionModel>(AcademicSessionSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetAcademicSession(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "AcademicSession.Id",
                ["UniversityId_University"] = "University_alias1.UniversityName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                AcademicSessionSQLQuery.BaseQuery,
                AcademicSessionSQLQuery.CountQuery,
                orderBy: "AcademicSession.Id",
                tableAlias: "AcademicSession",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<AcademicSessionModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetAcademicSession_AcademicSessionListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "AcademicSession.Id",
                ["UniversityId_University"] = "University_alias1.UniversityName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                AcademicSessionSQLQuery.BaseQuery_AcademicSessionListProfile,
                AcademicSessionSQLQuery.CountQuery_AcademicSessionListProfile,
                orderBy: "AcademicSession.Id",
                tableAlias: "AcademicSession",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<AcademicSessionListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateAcademicSession(AcademicSessionModel academicsession)
        {
            academicsession.CREATEDBY = _userInfo.UserId;
            academicsession.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(AcademicSessionSQLQuery.Create, academicsession);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create AcademicSession" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateAcademicSession(AcademicSessionModel academicsession)
        {
            academicsession.MODIFIEDBY = _userInfo.UserId;
            academicsession.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(AcademicSessionSQLQuery.Update, academicsession);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = academicsession.ID,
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

        public async Task<bool> DeleteAcademicSession(Int32 academicsession)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(AcademicSessionSQLQuery.Delete, new { Id = academicsession });
            return rows > 0;
        }

        #endregion

        #region Post & Put for AcademicSessionForm
        public async Task<CreationResponseModel<Int32>> CreateAcademicSessionForm(AcademicSessionModel academicsession)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(AcademicSessionSQLQuery.CreateAcademicSessionForm, academicsession);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateAcademicSessionForm(AcademicSessionModel academicsession)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(AcademicSessionSQLQuery.UpdateAcademicSessionForm, academicsession);
             return new CreationResponseModel<Int32>{Id=academicsession.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<AcademicSessionReferenceResponse>> GetAcademicSessionAllControlReferencesAsync(Int32 academicsessionId)
         {
             using var connection = _context.CreateConnection();
             var response = new AcademicSessionReferenceResponse
             {
                AcademicSessionId = academicsessionId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("AdmissionSession","AcademicSessionId","AcademicSession","SessionName","Academic Year","AdmissionSessionForm"),
               ("StudentProfile","AdmissionSessionId","AcademicSession","SessionName","Admission Cohort Year","StudentProfileForm"),
               ("StudentAcademicHistory","AcademicSessionId","AcademicSession","SessionName","Academic Session","StudentAcademicHistoryForm"),
               ("ClassTimetable","AcademicSessionId","AcademicSession","SessionName","Session","ClassTimetableForm"),
               ("ExamSession","AcademicSessionId","AcademicSession","SessionName","Academic Year","ExamSessionForm"),
               ("FeeStructure","AcademicSessionId","AcademicSession","SessionName","Academic Session","FeeStructureForm"),
               ("FeeInvoice","AcademicSessionId","AcademicSession","SessionName","Academic Session","FeeInvoiceForm"),
               ("ScholarshipAward","AcademicSessionId","AcademicSession","SessionName","Academic Session","ScholarshipAwardForm"),
               ("PlacementDrive","AcademicSessionId","AcademicSession","SessionName","Placement Batch","PlacementDriveForm"),
               ("IqacEvidence","AcademicSessionId","AcademicSession","SessionName","Assessment Cycle","IqacEvidenceForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @academicsessionId";

               var values = (await connection.QueryAsync<string>(sql, new { academicsessionId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @academicsessionId";

               var values = (await connection.QueryAsync<string>(sql, new { academicsessionId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<AcademicSessionReferenceResponse> { response };
         }
         private static void InitResponseBuckets(AcademicSessionReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<AcademicSessionReferenceResponse>> GetAcademicSessionReferencesAsync(Int32 academicsessionId)
        {
            var allResponses = new List<AcademicSessionReferenceResponse>();

            var checkboxResponses = await GetAcademicSessionAllControlReferencesAsync(academicsessionId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetAcademicSessionAllControlReferencesAsync(academicsessionId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
