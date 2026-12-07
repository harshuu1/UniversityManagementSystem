using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.PaymentCollection;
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
using Application.Modules.PaymentCollection.Queries;
using Entities.Models.Auth;

using DTOs.PaymentCollection.List;
using Services.Helper;
namespace Repositories
{
    public class PaymentCollectionRepository(DbContext context, UserInfo userInfo) : IPaymentCollection
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<PaymentCollectionModel?> GetPaymentCollectionById(Int32  paymentcollection)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<PaymentCollectionModel?>(PaymentCollectionSQLQuery.GetById, new { Id = paymentcollection });


                return result;
        }
        public async Task<List<PaymentCollectionModel>> GetAllPaymentCollection()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<PaymentCollectionModel>(PaymentCollectionSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetPaymentCollection(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "PaymentCollection.Id",
                ["FeeInvoiceId_FeeInvoice"] = "FeeInvoice_alias1.InvoiceNumber",
                ["StudentId_StudentProfile"] = "StudentProfile_alias2.FullName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                PaymentCollectionSQLQuery.BaseQuery,
                PaymentCollectionSQLQuery.CountQuery,
                orderBy: "PaymentCollection.Id",
                tableAlias: "PaymentCollection",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<PaymentCollectionModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetPaymentCollection_PaymentCollectionListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "PaymentCollection.Id",
                ["FeeInvoiceId_FeeInvoice"] = "FeeInvoice_alias1.InvoiceNumber",
                ["StudentId_StudentProfile"] = "StudentProfile_alias2.FullName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                PaymentCollectionSQLQuery.BaseQuery_PaymentCollectionListProfile,
                PaymentCollectionSQLQuery.CountQuery_PaymentCollectionListProfile,
                orderBy: "PaymentCollection.Id",
                tableAlias: "PaymentCollection",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<PaymentCollectionListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreatePaymentCollection(PaymentCollectionModel paymentcollection)
        {
            paymentcollection.CREATEDBY = _userInfo.UserId;
            paymentcollection.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(PaymentCollectionSQLQuery.Create, paymentcollection);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create PaymentCollection" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdatePaymentCollection(PaymentCollectionModel paymentcollection)
        {
            paymentcollection.MODIFIEDBY = _userInfo.UserId;
            paymentcollection.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(PaymentCollectionSQLQuery.Update, paymentcollection);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = paymentcollection.ID,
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

        public async Task<bool> DeletePaymentCollection(Int32 paymentcollection)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(PaymentCollectionSQLQuery.Delete, new { Id = paymentcollection });
            return rows > 0;
        }

        #endregion

        #region Post & Put for PaymentCollectionForm
        public async Task<CreationResponseModel<Int32>> CreatePaymentCollectionForm(PaymentCollectionModel paymentcollection)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(PaymentCollectionSQLQuery.CreatePaymentCollectionForm, paymentcollection);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdatePaymentCollectionForm(PaymentCollectionModel paymentcollection)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(PaymentCollectionSQLQuery.UpdatePaymentCollectionForm, paymentcollection);
             return new CreationResponseModel<Int32>{Id=paymentcollection.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<PaymentCollectionReferenceResponse>> GetPaymentCollectionReferencesAsync(Int32 paymentcollectionId)
        {
            var allResponses = new List<PaymentCollectionReferenceResponse>();

            return allResponses;
        }

        #endregion

    }
}
