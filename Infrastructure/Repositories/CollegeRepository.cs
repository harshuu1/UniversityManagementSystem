using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.College;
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
using Application.Modules.College.Queries;
using Entities.Models.Auth;
using Entities.Models.Campus;

using DTOs.College.List;
using Services.Helper;
namespace Repositories
{
    public class CollegeRepository(DbContext context, UserInfo userInfo) : ICollege
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region CampusDropDown Method
        public async Task<IEnumerable<CampusModel>>  GetCampusByUniversityId(Int32 UniversityId)
        {

            using var connection = _context.CreateConnection();
                return await connection.QueryAsync<CampusModel>(CollegeSQLQuery.CampusbyUniversity, new {UniversityId});
        }
            #endregion

        #region GET

        public async Task<CollegeModel?> GetCollegeById(Int32  college)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(CollegeSQLQuery.GetById, "College", userPlantId) : CollegeSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<CollegeModel?>(sqlById, new { Id = college, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<CollegeModel>> GetAllCollege()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(CollegeSQLQuery.Get, "College", userPlantId) : CollegeSQLQuery.Get;
               var result= await connection.QueryAsync<CollegeModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetCollege(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "College.Id",
                ["UniversityId_University"] = "University_alias1.UniversityName",
                ["PlantId_Campus"] = "Campus_alias2.CampusName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[College].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                CollegeSQLQuery.BaseQuery,
                CollegeSQLQuery.CountQuery,
                orderBy: "College.Id",
                tableAlias: "College",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<CollegeModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetCollege_CollegeListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "College.Id",
                ["UniversityId_University"] = "University_alias1.UniversityName",
                ["PlantId_Campus"] = "Campus_alias2.CampusName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[College].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                CollegeSQLQuery.BaseQuery_CollegeListProfile,
                CollegeSQLQuery.CountQuery_CollegeListProfile,
                orderBy: "College.Id",
                tableAlias: "College",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<CollegeListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateCollege(CollegeModel college)
        {
            college.CREATEDBY = _userInfo.UserId;
            college.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(college, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(CollegeSQLQuery.Create, college);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create College" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateCollege(CollegeModel college)
        {
            college.MODIFIEDBY = _userInfo.UserId;
            college.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(CollegeSQLQuery.GetById, "College", userPlantId), new { Id = college.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(college, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(CollegeSQLQuery.Update, college);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = college.ID,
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

        public async Task<bool> DeleteCollege(Int32 college)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(CollegeSQLQuery.Delete, "", userPlantId) : CollegeSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = college, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for CollegeForm
        public async Task<CreationResponseModel<Int32>> CreateCollegeForm(CollegeModel college)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(college, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(CollegeSQLQuery.CreateCollegeForm, college);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateCollegeForm(CollegeModel college)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(CollegeSQLQuery.GetById, "College", userPlantId), new { Id = college.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(college, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(CollegeSQLQuery.UpdateCollegeForm, college);
             return new CreationResponseModel<Int32>{Id=college.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<CollegeReferenceResponse>> GetCollegeAllControlReferencesAsync(Int32 collegeId)
         {
             using var connection = _context.CreateConnection();
             var response = new CollegeReferenceResponse
             {
                CollegeId = collegeId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("Department","CollegeId","College","CollegeName","College (Cascades by Campus)","DepartmentForm"),
               ("College","PlantId","College","UniversityId","Campus (Cascades by University)","CollegeForm"),
               ("Department","CollegeId","College","PlantId","College (Cascades by Campus)","DepartmentForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @collegeId";

               var values = (await connection.QueryAsync<string>(sql, new { collegeId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @collegeId";

               var values = (await connection.QueryAsync<string>(sql, new { collegeId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<CollegeReferenceResponse> { response };
         }
         private static void InitResponseBuckets(CollegeReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<CollegeReferenceResponse>> GetCollegeReferencesAsync(Int32 collegeId)
        {
            var allResponses = new List<CollegeReferenceResponse>();

            var checkboxResponses = await GetCollegeAllControlReferencesAsync(collegeId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetCollegeAllControlReferencesAsync(collegeId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
