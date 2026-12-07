using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.FeeInvoiceLine;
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
using Application.Modules.FeeInvoiceLine.Queries;
using Entities.Models.Auth;

using DTOs.FeeInvoiceLine.List;
using Services.Helper;
namespace Repositories
{
    public class FeeInvoiceLineRepository(DbContext context, UserInfo userInfo) : IFeeInvoiceLine
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<FeeInvoiceLineModel?> GetFeeInvoiceLineById(Int32  feeinvoiceline)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<FeeInvoiceLineModel?>(FeeInvoiceLineSQLQuery.GetById, new { Id = feeinvoiceline });


                return result;
        }
        public async Task<List<FeeInvoiceLineModel>> GetAllFeeInvoiceLine()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<FeeInvoiceLineModel>(FeeInvoiceLineSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetFeeInvoiceLine(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "FeeInvoiceLine.Id",
                ["FeeHeadId_FeeHead"] = "FeeHead_alias1.FeeHeadName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                FeeInvoiceLineSQLQuery.BaseQuery,
                FeeInvoiceLineSQLQuery.CountQuery,
                orderBy: "FeeInvoiceLine.Id",
                tableAlias: "FeeInvoiceLine",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<FeeInvoiceLineModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetFeeInvoiceLine_FeeInvoiceLineListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "FeeInvoiceLine.Id",
                ["FeeHeadId_FeeHead"] = "FeeHead_alias1.FeeHeadName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                FeeInvoiceLineSQLQuery.BaseQuery_FeeInvoiceLineListProfile,
                FeeInvoiceLineSQLQuery.CountQuery_FeeInvoiceLineListProfile,
                orderBy: "FeeInvoiceLine.Id",
                tableAlias: "FeeInvoiceLine",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<FeeInvoiceLineListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateFeeInvoiceLine(FeeInvoiceLineModel feeinvoiceline)
        {
            feeinvoiceline.CREATEDBY = _userInfo.UserId;
            feeinvoiceline.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(FeeInvoiceLineSQLQuery.Create, feeinvoiceline);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create FeeInvoiceLine" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateFeeInvoiceLine(FeeInvoiceLineModel feeinvoiceline)
        {
            feeinvoiceline.MODIFIEDBY = _userInfo.UserId;
            feeinvoiceline.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(FeeInvoiceLineSQLQuery.Update, feeinvoiceline);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = feeinvoiceline.ID,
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

        public async Task<bool> DeleteFeeInvoiceLine(Int32 feeinvoiceline)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(FeeInvoiceLineSQLQuery.Delete, new { Id = feeinvoiceline });
            return rows > 0;
        }

        #endregion

        #region Post & Put for FeeInvoiceLineForm
        public async Task<CreationResponseModel<Int32>> CreateFeeInvoiceLineForm(FeeInvoiceLineModel feeinvoiceline)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(FeeInvoiceLineSQLQuery.CreateFeeInvoiceLineForm, feeinvoiceline);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateFeeInvoiceLineForm(FeeInvoiceLineModel feeinvoiceline)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(FeeInvoiceLineSQLQuery.UpdateFeeInvoiceLineForm, feeinvoiceline);
             return new CreationResponseModel<Int32>{Id=feeinvoiceline.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<FeeInvoiceLineReferenceResponse>> GetFeeInvoiceLineReferencesAsync(Int32 feeinvoicelineId)
        {
            var allResponses = new List<FeeInvoiceLineReferenceResponse>();

            return allResponses;
        }

        #endregion

    }
}
