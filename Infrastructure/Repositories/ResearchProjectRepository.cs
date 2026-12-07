using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.ResearchProject;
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
using Application.Modules.ResearchProject.Queries;
using Entities.Models.Auth;

using DTOs.ResearchProject.List;
using Services.Helper;
namespace Repositories
{
    public class ResearchProjectRepository(DbContext context, UserInfo userInfo) : IResearchProject
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<ResearchProjectModel?> GetResearchProjectById(Int32  researchproject)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(ResearchProjectSQLQuery.GetById, "ResearchProject", userPlantId) : ResearchProjectSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<ResearchProjectModel?>(sqlById, new { Id = researchproject, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<ResearchProjectModel>> GetAllResearchProject()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(ResearchProjectSQLQuery.Get, "ResearchProject", userPlantId) : ResearchProjectSQLQuery.Get;
               var result= await connection.QueryAsync<ResearchProjectModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetResearchProject(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ResearchProject.Id",
                ["PlantId_Campus"] = "Campus_alias1.CampusName",
                ["PrincipalInvestigatorId_FacultyMember"] = "FacultyMember_alias2.FullName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[ResearchProject].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ResearchProjectSQLQuery.BaseQuery,
                ResearchProjectSQLQuery.CountQuery,
                orderBy: "ResearchProject.Id",
                tableAlias: "ResearchProject",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<ResearchProjectModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetResearchProject_ResearchProjectListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ResearchProject.Id",
                ["PlantId_Campus"] = "Campus_alias1.CampusName",
                ["PrincipalInvestigatorId_FacultyMember"] = "FacultyMember_alias2.FullName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[ResearchProject].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ResearchProjectSQLQuery.BaseQuery_ResearchProjectListProfile,
                ResearchProjectSQLQuery.CountQuery_ResearchProjectListProfile,
                orderBy: "ResearchProject.Id",
                tableAlias: "ResearchProject",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<ResearchProjectListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateResearchProject(ResearchProjectModel researchproject)
        {
            researchproject.CREATEDBY = _userInfo.UserId;
            researchproject.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(researchproject, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(ResearchProjectSQLQuery.Create, researchproject);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create ResearchProject" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateResearchProject(ResearchProjectModel researchproject)
        {
            researchproject.MODIFIEDBY = _userInfo.UserId;
            researchproject.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(ResearchProjectSQLQuery.GetById, "ResearchProject", userPlantId), new { Id = researchproject.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(researchproject, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(ResearchProjectSQLQuery.Update, researchproject);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = researchproject.ID,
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

        public async Task<bool> DeleteResearchProject(Int32 researchproject)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(ResearchProjectSQLQuery.Delete, "", userPlantId) : ResearchProjectSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = researchproject, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for ResearchProjectForm
        public async Task<CreationResponseModel<Int32>> CreateResearchProjectForm(ResearchProjectModel researchproject)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(researchproject, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(ResearchProjectSQLQuery.CreateResearchProjectForm, researchproject);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateResearchProjectForm(ResearchProjectModel researchproject)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(ResearchProjectSQLQuery.GetById, "ResearchProject", userPlantId), new { Id = researchproject.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(researchproject, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(ResearchProjectSQLQuery.UpdateResearchProjectForm, researchproject);
             return new CreationResponseModel<Int32>{Id=researchproject.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<ResearchProjectReferenceResponse>> GetResearchProjectAllControlReferencesAsync(Int32 researchprojectId)
         {
             using var connection = _context.CreateConnection();
             var response = new ResearchProjectReferenceResponse
             {
                ResearchProjectId = researchprojectId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("ResearchPublication","ResearchProjectId","ResearchProject","ProjectTitle","Linked Grant","ResearchPublicationForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @researchprojectId";

               var values = (await connection.QueryAsync<string>(sql, new { researchprojectId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @researchprojectId";

               var values = (await connection.QueryAsync<string>(sql, new { researchprojectId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<ResearchProjectReferenceResponse> { response };
         }
         private static void InitResponseBuckets(ResearchProjectReferenceResponse response,string formName,string uiLabel)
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
        private async Task<IEnumerable<ResearchProjectReferenceResponse>> GetResearchProjectDocumentReferencesAsync(Int32 researchprojectId)
        {
            using var connection = _context.CreateConnection();

            var response = new ResearchProjectReferenceResponse()
            {
                ResearchProjectId = researchprojectId,
                ChildTableNames = new List<string>(),
                NamesByTable = new Dictionary<string, List<string>>(),
                MoreCountByTable = new Dictionary<string, int>(),
                DocumentName = new List<string>()
            };

            var childTableMappings = new List<(string TableName, string ForeignKey, string FormName)>
            {
                ("ResearchProjectFormDocument", "ResearchProjectFormId", "ResearchProjectFormDocument")
            };
            foreach (var map in childTableMappings)
            {
                var sql = $@"
                SELECT D.Name
                FROM [app].{map.TableName} CT
                INNER JOIN [admin].Documents D ON D.Id = CT.DocumentID
                WHERE CT.{map.ForeignKey} = @researchprojectId";
            var refs = (await connection.QueryAsync<string>(sql, new { researchprojectId })).ToList();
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

            return new List<ResearchProjectReferenceResponse> { response };
        }
        public async Task<IEnumerable<ResearchProjectReferenceResponse>> GetResearchProjectReferencesAsync(Int32 researchprojectId)
        {
            var allResponses = new List<ResearchProjectReferenceResponse>();

            var checkboxResponses = await GetResearchProjectAllControlReferencesAsync(researchprojectId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetResearchProjectAllControlReferencesAsync(researchprojectId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            var documentResponses = await GetResearchProjectDocumentReferencesAsync(researchprojectId);
            if (documentResponses != null && documentResponses.Any())
            allResponses.AddRange(documentResponses);

            return allResponses;
        }

        #endregion

    }
}
