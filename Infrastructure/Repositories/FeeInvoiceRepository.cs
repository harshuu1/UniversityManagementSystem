using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.FeeInvoice;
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
using Application.Modules.FeeInvoice.Queries;
using Entities.Models.Auth;

using DTOs.FeeInvoice.List;
using Services.Helper;
namespace Repositories
{
    public class FeeInvoiceRepository(DbContext context, UserInfo userInfo) : IFeeInvoice
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<FeeInvoiceModel?> GetFeeInvoiceById(Int32  feeinvoice)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(FeeInvoiceSQLQuery.GetById, "FeeInvoice", userPlantId) : FeeInvoiceSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<FeeInvoiceModel?>(sqlById, new { Id = feeinvoice, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<FeeInvoiceModel>> GetAllFeeInvoice()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(FeeInvoiceSQLQuery.Get, "FeeInvoice", userPlantId) : FeeInvoiceSQLQuery.Get;
               var result= await connection.QueryAsync<FeeInvoiceModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetFeeInvoice(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "FeeInvoice.Id",
                ["PlantId_Campus"] = "Campus_alias1.CampusName",
                ["StudentId_StudentProfile"] = "StudentProfile_alias2.FullName",
                ["AcademicSessionId_AcademicSession"] = "AcademicSession_alias3.SessionName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[FeeInvoice].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                FeeInvoiceSQLQuery.BaseQuery,
                FeeInvoiceSQLQuery.CountQuery,
                orderBy: "FeeInvoice.Id",
                tableAlias: "FeeInvoice",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<FeeInvoiceModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetFeeInvoice_FeeInvoiceListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "FeeInvoice.Id",
                ["PlantId_Campus"] = "Campus_alias1.CampusName",
                ["StudentId_StudentProfile"] = "StudentProfile_alias2.FullName",
                ["AcademicSessionId_AcademicSession"] = "AcademicSession_alias3.SessionName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[FeeInvoice].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                FeeInvoiceSQLQuery.BaseQuery_FeeInvoiceListProfile,
                FeeInvoiceSQLQuery.CountQuery_FeeInvoiceListProfile,
                orderBy: "FeeInvoice.Id",
                tableAlias: "FeeInvoice",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<FeeInvoiceListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateFeeInvoice(FeeInvoiceModel feeinvoice)
        {
            feeinvoice.CREATEDBY = _userInfo.UserId;
            feeinvoice.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(feeinvoice, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(FeeInvoiceSQLQuery.Create, feeinvoice);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create FeeInvoice" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateFeeInvoice(FeeInvoiceModel feeinvoice)
        {
            feeinvoice.MODIFIEDBY = _userInfo.UserId;
            feeinvoice.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(FeeInvoiceSQLQuery.GetById, "FeeInvoice", userPlantId), new { Id = feeinvoice.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(feeinvoice, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(FeeInvoiceSQLQuery.Update, feeinvoice);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = feeinvoice.ID,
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

        public async Task<bool> DeleteFeeInvoice(Int32 feeinvoice)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(FeeInvoiceSQLQuery.Delete, "", userPlantId) : FeeInvoiceSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = feeinvoice, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for FeeInvoiceForm
        public async Task<CreationResponseModel<Int32>> CreateFeeInvoiceForm(FeeInvoiceModel feeinvoice)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(feeinvoice, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(FeeInvoiceSQLQuery.CreateFeeInvoiceForm, feeinvoice);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateFeeInvoiceForm(FeeInvoiceModel feeinvoice)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(FeeInvoiceSQLQuery.GetById, "FeeInvoice", userPlantId), new { Id = feeinvoice.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(feeinvoice, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(FeeInvoiceSQLQuery.UpdateFeeInvoiceForm, feeinvoice);
             return new CreationResponseModel<Int32>{Id=feeinvoice.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<FeeInvoiceReferenceResponse>> GetFeeInvoiceAllControlReferencesAsync(Int32 feeinvoiceId)
         {
             using var connection = _context.CreateConnection();
             var response = new FeeInvoiceReferenceResponse
             {
                FeeInvoiceId = feeinvoiceId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("PaymentCollection","FeeInvoiceId","FeeInvoice","InvoiceNumber","Fee Invoice","PaymentCollectionForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @feeinvoiceId";

               var values = (await connection.QueryAsync<string>(sql, new { feeinvoiceId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @feeinvoiceId";

               var values = (await connection.QueryAsync<string>(sql, new { feeinvoiceId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<FeeInvoiceReferenceResponse> { response };
         }
         private static void InitResponseBuckets(FeeInvoiceReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<FeeInvoiceReferenceResponse>> GetFeeInvoiceReferencesAsync(Int32 feeinvoiceId)
        {
            var allResponses = new List<FeeInvoiceReferenceResponse>();

            var checkboxResponses = await GetFeeInvoiceAllControlReferencesAsync(feeinvoiceId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetFeeInvoiceAllControlReferencesAsync(feeinvoiceId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            var ParentchildReference = await  GetFeeInvoiceParentChildReferencesAsync(feeinvoiceId);
            if (ParentchildReference != null && ParentchildReference.Any())
            allResponses.AddRange(ParentchildReference);

            return allResponses;
        }

          private async Task<IEnumerable<FeeInvoiceReferenceResponse>> GetFeeInvoiceParentChildReferencesAsync(Int32 feeinvoiceId,bool showAll = false) 
          {
               using var connection = _context.CreateConnection();

              var response = new FeeInvoiceReferenceResponse()
              {
                  ParentIdColumn = feeinvoiceId,
                   ChildTableNames = new List<string>(),
                   NamesByTable = new Dictionary<string, List<string>>(),
                   MoreCountByTable = new Dictionary<string, int>(),
                   DisplayColumnByTable = new Dictionary<string, string>(),
              };
               var childTableMappings = new List<(string TableName,string ForeignKey,string FormName,string DisplayColumn,string UiDisplayName)>
               {
                  ("feeinvoiceline", "feeinvoiceId", "FeeInvoiceLine Form", "LineCode", "Line Item Code"),
               };
               foreach (var child in childTableMappings)
               {
                   string cleanFormName = new string(child.FormName.Where(c => !char.IsWhiteSpace(c)).ToArray());

                   string sql = $@"SELECT [{child.DisplayColumn}] FROM [app].[{child.TableName}] WHERE [{child.ForeignKey}] = @ParentIdColumn AND [{child.DisplayColumn}] IS NOT NULL";

                   var records = (await connection.QueryAsync<string>(sql,new { ParentIdColumn = feeinvoiceId })).Where(v => !string.IsNullOrWhiteSpace(v)).ToList();

                   if (!records.Any())
                       continue;

                   response.HasChildReferences = true;
                   if (!response.ChildTableNames.Contains(cleanFormName))
                       response.ChildTableNames.Add(cleanFormName);

                   response.DisplayColumnByTable.TryAdd(cleanFormName, child.UiDisplayName);
                   response.NamesByTable.TryAdd(cleanFormName, new List<string>());
                   response.NamesByTable[cleanFormName].AddRange(records);

                   if (!showAll && response.NamesByTable[cleanFormName].Count > 3)
                   {
                      int remaining = response.NamesByTable[cleanFormName].Count - 3;
                      response.MoreCountByTable[cleanFormName] = remaining;
                      response.MoreCountByTable[cleanFormName] = remaining;

                      var visible = response.NamesByTable[cleanFormName].Take(3).ToList();
                      visible.Add($"+{remaining} more...");
                      response.NamesByTable[cleanFormName] = visible;
                   }
               }
         return new List<FeeInvoiceReferenceResponse> { response };
      }

    #endregion
    }
}
