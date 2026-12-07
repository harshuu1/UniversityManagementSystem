using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.FeeHead;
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
using Application.Modules.FeeHead.Queries;
using Entities.Models.Auth;

using DTOs.FeeHead.List;
using Services.Helper;
namespace Repositories
{
    public class FeeHeadRepository(DbContext context, UserInfo userInfo) : IFeeHead
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<FeeHeadModel?> GetFeeHeadById(Int32  feehead)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<FeeHeadModel?>(FeeHeadSQLQuery.GetById, new { Id = feehead });


                return result;
        }
        public async Task<List<FeeHeadModel>> GetAllFeeHead()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<FeeHeadModel>(FeeHeadSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetFeeHead(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "FeeHead.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                FeeHeadSQLQuery.BaseQuery,
                FeeHeadSQLQuery.CountQuery,
                orderBy: "FeeHead.Id",
                tableAlias: "FeeHead",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<FeeHeadModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetFeeHead_FeeHeadListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "FeeHead.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                FeeHeadSQLQuery.BaseQuery_FeeHeadListProfile,
                FeeHeadSQLQuery.CountQuery_FeeHeadListProfile,
                orderBy: "FeeHead.Id",
                tableAlias: "FeeHead",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<FeeHeadListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateFeeHead(FeeHeadModel feehead)
        {
            feehead.CREATEDBY = _userInfo.UserId;
            feehead.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(FeeHeadSQLQuery.Create, feehead);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create FeeHead" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateFeeHead(FeeHeadModel feehead)
        {
            feehead.MODIFIEDBY = _userInfo.UserId;
            feehead.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(FeeHeadSQLQuery.Update, feehead);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = feehead.ID,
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

        public async Task<bool> DeleteFeeHead(Int32 feehead)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(FeeHeadSQLQuery.Delete, new { Id = feehead });
            return rows > 0;
        }

        #endregion

        #region Post & Put for FeeHeadForm
        public async Task<CreationResponseModel<Int32>> CreateFeeHeadForm(FeeHeadModel feehead)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(FeeHeadSQLQuery.CreateFeeHeadForm, feehead);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateFeeHeadForm(FeeHeadModel feehead)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(FeeHeadSQLQuery.UpdateFeeHeadForm, feehead);
             return new CreationResponseModel<Int32>{Id=feehead.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<FeeHeadReferenceResponse>> GetFeeHeadAllControlReferencesAsync(Int32 feeheadId)
         {
             using var connection = _context.CreateConnection();
             var response = new FeeHeadReferenceResponse
             {
                FeeHeadId = feeheadId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("FeeInvoiceLine","FeeHeadId","FeeHead","FeeHeadName","Fee Head","FeeInvoiceLineForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @feeheadId";

               var values = (await connection.QueryAsync<string>(sql, new { feeheadId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @feeheadId";

               var values = (await connection.QueryAsync<string>(sql, new { feeheadId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<FeeHeadReferenceResponse> { response };
         }
         private static void InitResponseBuckets(FeeHeadReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<FeeHeadReferenceResponse>> GetFeeHeadReferencesAsync(Int32 feeheadId)
        {
            var allResponses = new List<FeeHeadReferenceResponse>();

            var checkboxResponses = await GetFeeHeadAllControlReferencesAsync(feeheadId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetFeeHeadAllControlReferencesAsync(feeheadId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
