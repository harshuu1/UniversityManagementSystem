using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.University;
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
using Application.Modules.University.Queries;
using Entities.Models.Auth;

using DTOs.University.List;
using Services.Helper;
namespace Repositories
{
    public class UniversityRepository(DbContext context, UserInfo userInfo) : IUniversity
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<UniversityModel?> GetUniversityById(Int32  university)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<UniversityModel?>(UniversitySQLQuery.GetById, new { Id = university });

                  if (result.Universitylogo != null && result.Universitylogo.Length > 0)
                  {
                      result.UniversitylogoImageBase64 = "data:image/jpeg;base64," + Convert.ToBase64String(result.Universitylogo);
                  }

                return result;
        }
        public async Task<List<UniversityModel>> GetAllUniversity()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<UniversityModel>(UniversitySQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetUniversity(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "University.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                UniversitySQLQuery.BaseQuery,
                UniversitySQLQuery.CountQuery,
                orderBy: "University.Id",
                tableAlias: "University",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<UniversityModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetUniversity_UniversityListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "University.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                UniversitySQLQuery.BaseQuery_UniversityListProfile,
                UniversitySQLQuery.CountQuery_UniversityListProfile,
                orderBy: "University.Id",
                tableAlias: "University",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<UniversityListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateUniversity(UniversityModel university)
        {
            university.CREATEDBY = _userInfo.UserId;
            university.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(UniversitySQLQuery.Create, university);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create University" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateUniversity(UniversityModel university)
        {
            university.MODIFIEDBY = _userInfo.UserId;
            university.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(UniversitySQLQuery.Update, university);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = university.ID,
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

        public async Task<bool> DeleteUniversity(Int32 university)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(UniversitySQLQuery.Delete, new { Id = university });
            return rows > 0;
        }

        #endregion

        #region Post & Put for UniversityForm
        public async Task<CreationResponseModel<Int32>> CreateUniversityForm(UniversityModel university)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(UniversitySQLQuery.CreateUniversityForm, university);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateUniversityForm(UniversityModel university)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(UniversitySQLQuery.UpdateUniversityForm, university);
             return new CreationResponseModel<Int32>{Id=university.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<UniversityReferenceResponse>> GetUniversityAllControlReferencesAsync(Int32 universityId)
         {
             using var connection = _context.CreateConnection();
             var response = new UniversityReferenceResponse
             {
                UniversityId = universityId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("Campus","UniversityId","University","UniversityName","Parent University","CampusForm"),
               ("College","UniversityId","University","UniversityName","University","CollegeForm"),
               ("AcademicSession","UniversityId","University","UniversityName","University","AcademicSessionForm"),
               ("AcademicCouncilMeeting","UniversityId","University","UniversityName","University","AcademicCouncilMeetingForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @universityId";

               var values = (await connection.QueryAsync<string>(sql, new { universityId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @universityId";

               var values = (await connection.QueryAsync<string>(sql, new { universityId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<UniversityReferenceResponse> { response };
         }
         private static void InitResponseBuckets(UniversityReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<UniversityReferenceResponse>> GetUniversityReferencesAsync(Int32 universityId)
        {
            var allResponses = new List<UniversityReferenceResponse>();

            var checkboxResponses = await GetUniversityAllControlReferencesAsync(universityId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetUniversityAllControlReferencesAsync(universityId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
