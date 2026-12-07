using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.TransportPass;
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
using Application.Modules.TransportPass.Queries;
using Entities.Models.Auth;

using DTOs.TransportPass.List;
using Services.Helper;
namespace Repositories
{
    public class TransportPassRepository(DbContext context, UserInfo userInfo) : ITransportPass
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<TransportPassModel?> GetTransportPassById(Int32  transportpass)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<TransportPassModel?>(TransportPassSQLQuery.GetById, new { Id = transportpass });


                return result;
        }
        public async Task<List<TransportPassModel>> GetAllTransportPass()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<TransportPassModel>(TransportPassSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetTransportPass(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "TransportPass.Id",
                ["RouteId_TransportRoute"] = "TransportRoute_alias1.RouteName",
                ["StudentId_StudentProfile"] = "StudentProfile_alias2.FullName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                TransportPassSQLQuery.BaseQuery,
                TransportPassSQLQuery.CountQuery,
                orderBy: "TransportPass.Id",
                tableAlias: "TransportPass",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<TransportPassModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetTransportPass_TransportPassListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "TransportPass.Id",
                ["RouteId_TransportRoute"] = "TransportRoute_alias1.RouteName",
                ["StudentId_StudentProfile"] = "StudentProfile_alias2.FullName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                TransportPassSQLQuery.BaseQuery_TransportPassListProfile,
                TransportPassSQLQuery.CountQuery_TransportPassListProfile,
                orderBy: "TransportPass.Id",
                tableAlias: "TransportPass",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<TransportPassListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateTransportPass(TransportPassModel transportpass)
        {
            transportpass.CREATEDBY = _userInfo.UserId;
            transportpass.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(TransportPassSQLQuery.Create, transportpass);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create TransportPass" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateTransportPass(TransportPassModel transportpass)
        {
            transportpass.MODIFIEDBY = _userInfo.UserId;
            transportpass.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(TransportPassSQLQuery.Update, transportpass);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = transportpass.ID,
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

        public async Task<bool> DeleteTransportPass(Int32 transportpass)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(TransportPassSQLQuery.Delete, new { Id = transportpass });
            return rows > 0;
        }

        #endregion

        #region Post & Put for TransportPassForm
        public async Task<CreationResponseModel<Int32>> CreateTransportPassForm(TransportPassModel transportpass)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(TransportPassSQLQuery.CreateTransportPassForm, transportpass);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateTransportPassForm(TransportPassModel transportpass)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(TransportPassSQLQuery.UpdateTransportPassForm, transportpass);
             return new CreationResponseModel<Int32>{Id=transportpass.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<TransportPassReferenceResponse>> GetTransportPassReferencesAsync(Int32 transportpassId)
        {
            var allResponses = new List<TransportPassReferenceResponse>();

            return allResponses;
        }

        #endregion

    }
}
