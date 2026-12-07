using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.PlacementDrive;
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
using Application.Modules.PlacementDrive.Queries;
using Entities.Models.Auth;

using DTOs.PlacementDrive.List;
using Services.Helper;
namespace Repositories
{
    public class PlacementDriveRepository(DbContext context, UserInfo userInfo) : IPlacementDrive
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region PlacementDrive_EligiblePrograms Mapping Methods

        public async Task DeletePlacementDrive_EligibleProgramsMappingsByPlacementDriveId(Int32 placementdriveId)
        {
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(PlacementDriveSQLQuery.DeletePlacementDrive_EligibleProgramsMappingsByPlacementDriveId, new { PlacementDriveID = placementdriveId });
        }

        public async Task SavePlacementDrive_EligibleProgramsMappings(List<PlacementDrive_EligibleProgramsModel> mappings)
        {
            if (mappings == null || !mappings.Any()) return;
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(PlacementDriveSQLQuery.InsertPlacementDrive_EligibleProgramsMappings, mappings);
        }

        #endregion


        #region GET

        public async Task<PlacementDriveModel?> GetPlacementDriveById(Int32  placementdrive)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<PlacementDriveModel?>(PlacementDriveSQLQuery.GetById, new { Id = placementdrive });


                return result;
        }
        public async Task<List<PlacementDriveModel>> GetAllPlacementDrive()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<PlacementDriveModel>(PlacementDriveSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetPlacementDrive(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "PlacementDrive.Id",
                ["RecruiterId_RecruiterCompany"] = "RecruiterCompany_alias1.CompanyName",
                ["AcademicSessionId_AcademicSession"] = "AcademicSession_alias2.SessionName",
                ["EligiblePrograms_AcademicProgram"] = "EligiblePrograms_ms_values.EligiblePrograms_ms",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                PlacementDriveSQLQuery.BaseQuery,
                PlacementDriveSQLQuery.CountQuery,
                orderBy: "PlacementDrive.Id",
                tableAlias: "PlacementDrive",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<PlacementDriveModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetPlacementDrive_PlacementDriveListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "PlacementDrive.Id",
                ["RecruiterId_RecruiterCompany"] = "RecruiterCompany_alias1.CompanyName",
                ["AcademicSessionId_AcademicSession"] = "AcademicSession_alias2.SessionName",
                ["EligiblePrograms_AcademicProgram"] = "EligiblePrograms_ms_values.EligiblePrograms_ms",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                PlacementDriveSQLQuery.BaseQuery_PlacementDriveListProfile,
                PlacementDriveSQLQuery.CountQuery_PlacementDriveListProfile,
                orderBy: "PlacementDrive.Id",
                tableAlias: "PlacementDrive",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<PlacementDriveListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreatePlacementDrive(PlacementDriveModel placementdrive)
        {
            placementdrive.CREATEDBY = _userInfo.UserId;
            placementdrive.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(PlacementDriveSQLQuery.Create, placementdrive);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create PlacementDrive" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdatePlacementDrive(PlacementDriveModel placementdrive)
        {
            placementdrive.MODIFIEDBY = _userInfo.UserId;
            placementdrive.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(PlacementDriveSQLQuery.Update, placementdrive);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = placementdrive.ID,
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

        public async Task<bool> DeletePlacementDrive(Int32 placementdrive)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(PlacementDriveSQLQuery.Delete, new { Id = placementdrive });
            return rows > 0;
        }

        #endregion

        #region Post & Put for PlacementDriveForm
        public async Task<CreationResponseModel<Int32>> CreatePlacementDriveForm(PlacementDriveModel placementdrive)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(PlacementDriveSQLQuery.CreatePlacementDriveForm, placementdrive);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdatePlacementDriveForm(PlacementDriveModel placementdrive)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(PlacementDriveSQLQuery.UpdatePlacementDriveForm, placementdrive);
             return new CreationResponseModel<Int32>{Id=placementdrive.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<PlacementDriveReferenceResponse>> GetPlacementDriveAllControlReferencesAsync(Int32 placementdriveId)
         {
             using var connection = _context.CreateConnection();
             var response = new PlacementDriveReferenceResponse
             {
                PlacementDriveId = placementdriveId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("PlacementOffer","PlacementDriveId","PlacementDrive","DriveCode","Placement Drive","PlacementOfferForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @placementdriveId";

               var values = (await connection.QueryAsync<string>(sql, new { placementdriveId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @placementdriveId";

               var values = (await connection.QueryAsync<string>(sql, new { placementdriveId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<PlacementDriveReferenceResponse> { response };
         }
         private static void InitResponseBuckets(PlacementDriveReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<PlacementDriveReferenceResponse>> GetPlacementDriveReferencesAsync(Int32 placementdriveId)
        {
            var allResponses = new List<PlacementDriveReferenceResponse>();

            var checkboxResponses = await GetPlacementDriveAllControlReferencesAsync(placementdriveId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetPlacementDriveAllControlReferencesAsync(placementdriveId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
