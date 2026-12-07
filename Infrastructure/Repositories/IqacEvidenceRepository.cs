using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.IqacEvidence;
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
using Application.Modules.IqacEvidence.Queries;
using Entities.Models.Auth;
using Entities.Models.Department;

using DTOs.IqacEvidence.List;
using Services.Helper;
namespace Repositories
{
    public class IqacEvidenceRepository(DbContext context, UserInfo userInfo) : IIqacEvidence
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region DepartmentDropDown Method
        public async Task<IEnumerable<DepartmentModel>>  GetDepartmentByPlantId(Int32 PlantId)
        {

            using var connection = _context.CreateConnection();
                return await connection.QueryAsync<DepartmentModel>(IqacEvidenceSQLQuery.DepartmentbyCampus, new {PlantId});
        }
            #endregion

        #region GET

        public async Task<IqacEvidenceModel?> GetIqacEvidenceById(Int32  iqacevidence)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(IqacEvidenceSQLQuery.GetById, "IqacEvidence", userPlantId) : IqacEvidenceSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<IqacEvidenceModel?>(sqlById, new { Id = iqacevidence, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<IqacEvidenceModel>> GetAllIqacEvidence()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(IqacEvidenceSQLQuery.Get, "IqacEvidence", userPlantId) : IqacEvidenceSQLQuery.Get;
               var result= await connection.QueryAsync<IqacEvidenceModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetIqacEvidence(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "IqacEvidence.Id",
                ["PlantId_Campus"] = "Campus_alias1.CampusName",
                ["DepartmentId_Department"] = "Department_alias2.DepartmentName",
                ["CriterionId_IqacCriterion"] = "IqacCriterion_alias3.CriterionTitle",
                ["AcademicSessionId_AcademicSession"] = "AcademicSession_alias4.SessionName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[IqacEvidence].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                IqacEvidenceSQLQuery.BaseQuery,
                IqacEvidenceSQLQuery.CountQuery,
                orderBy: "IqacEvidence.Id",
                tableAlias: "IqacEvidence",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<IqacEvidenceModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetIqacEvidence_IqacEvidenceListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "IqacEvidence.Id",
                ["PlantId_Campus"] = "Campus_alias1.CampusName",
                ["DepartmentId_Department"] = "Department_alias2.DepartmentName",
                ["CriterionId_IqacCriterion"] = "IqacCriterion_alias3.CriterionTitle",
                ["AcademicSessionId_AcademicSession"] = "AcademicSession_alias4.SessionName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[IqacEvidence].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                IqacEvidenceSQLQuery.BaseQuery_IqacEvidenceListProfile,
                IqacEvidenceSQLQuery.CountQuery_IqacEvidenceListProfile,
                orderBy: "IqacEvidence.Id",
                tableAlias: "IqacEvidence",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<IqacEvidenceListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateIqacEvidence(IqacEvidenceModel iqacevidence)
        {
            iqacevidence.CREATEDBY = _userInfo.UserId;
            iqacevidence.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(iqacevidence, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(IqacEvidenceSQLQuery.Create, iqacevidence);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create IqacEvidence" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateIqacEvidence(IqacEvidenceModel iqacevidence)
        {
            iqacevidence.MODIFIEDBY = _userInfo.UserId;
            iqacevidence.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(IqacEvidenceSQLQuery.GetById, "IqacEvidence", userPlantId), new { Id = iqacevidence.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(iqacevidence, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(IqacEvidenceSQLQuery.Update, iqacevidence);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = iqacevidence.ID,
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

        public async Task<bool> DeleteIqacEvidence(Int32 iqacevidence)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(IqacEvidenceSQLQuery.Delete, "", userPlantId) : IqacEvidenceSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = iqacevidence, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for IqacEvidenceForm
        public async Task<CreationResponseModel<Int32>> CreateIqacEvidenceForm(IqacEvidenceModel iqacevidence)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(iqacevidence, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(IqacEvidenceSQLQuery.CreateIqacEvidenceForm, iqacevidence);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateIqacEvidenceForm(IqacEvidenceModel iqacevidence)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(IqacEvidenceSQLQuery.GetById, "IqacEvidence", userPlantId), new { Id = iqacevidence.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(iqacevidence, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(IqacEvidenceSQLQuery.UpdateIqacEvidenceForm, iqacevidence);
             return new CreationResponseModel<Int32>{Id=iqacevidence.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<IqacEvidenceReferenceResponse>> GetIqacEvidenceAllControlReferencesAsync(Int32 iqacevidenceId)
         {
             using var connection = _context.CreateConnection();
             var response = new IqacEvidenceReferenceResponse
             {
                IqacEvidenceId = iqacevidenceId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("IqacEvidence","DepartmentId","IqacEvidence","PlantId","Submitting Department (Cascades by Campus)","IqacEvidenceForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @iqacevidenceId";

               var values = (await connection.QueryAsync<string>(sql, new { iqacevidenceId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @iqacevidenceId";

               var values = (await connection.QueryAsync<string>(sql, new { iqacevidenceId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<IqacEvidenceReferenceResponse> { response };
         }
         private static void InitResponseBuckets(IqacEvidenceReferenceResponse response,string formName,string uiLabel)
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
        private async Task<IEnumerable<IqacEvidenceReferenceResponse>> GetIqacEvidenceDocumentReferencesAsync(Int32 iqacevidenceId)
        {
            using var connection = _context.CreateConnection();

            var response = new IqacEvidenceReferenceResponse()
            {
                IqacEvidenceId = iqacevidenceId,
                ChildTableNames = new List<string>(),
                NamesByTable = new Dictionary<string, List<string>>(),
                MoreCountByTable = new Dictionary<string, int>(),
                DocumentName = new List<string>()
            };

            var childTableMappings = new List<(string TableName, string ForeignKey, string FormName)>
            {
                ("IqacEvidenceFormDocument", "IqacEvidenceFormId", "IqacEvidenceFormDocument")
            };
            foreach (var map in childTableMappings)
            {
                var sql = $@"
                SELECT D.Name
                FROM [app].{map.TableName} CT
                INNER JOIN [admin].Documents D ON D.Id = CT.DocumentID
                WHERE CT.{map.ForeignKey} = @iqacevidenceId";
            var refs = (await connection.QueryAsync<string>(sql, new { iqacevidenceId })).ToList();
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

            return new List<IqacEvidenceReferenceResponse> { response };
        }
        public async Task<IEnumerable<IqacEvidenceReferenceResponse>> GetIqacEvidenceReferencesAsync(Int32 iqacevidenceId)
        {
            var allResponses = new List<IqacEvidenceReferenceResponse>();

            var checkboxResponses = await GetIqacEvidenceAllControlReferencesAsync(iqacevidenceId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetIqacEvidenceAllControlReferencesAsync(iqacevidenceId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            var documentResponses = await GetIqacEvidenceDocumentReferencesAsync(iqacevidenceId);
            if (documentResponses != null && documentResponses.Any())
            allResponses.AddRange(documentResponses);

            return allResponses;
        }

        #endregion

    }
}
