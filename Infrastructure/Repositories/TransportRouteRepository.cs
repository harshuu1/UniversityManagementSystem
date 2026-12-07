using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.TransportRoute;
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
using Application.Modules.TransportRoute.Queries;
using Entities.Models.Auth;

using DTOs.TransportRoute.List;
using Services.Helper;
namespace Repositories
{
    public class TransportRouteRepository(DbContext context, UserInfo userInfo) : ITransportRoute
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<TransportRouteModel?> GetTransportRouteById(Int32  transportroute)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<TransportRouteModel?>(TransportRouteSQLQuery.GetById, new { Id = transportroute });


                return result;
        }
        public async Task<List<TransportRouteModel>> GetAllTransportRoute()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<TransportRouteModel>(TransportRouteSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetTransportRoute(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "TransportRoute.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                TransportRouteSQLQuery.BaseQuery,
                TransportRouteSQLQuery.CountQuery,
                orderBy: "TransportRoute.Id",
                tableAlias: "TransportRoute",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<TransportRouteModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetTransportRoute_TransportRouteListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "TransportRoute.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                TransportRouteSQLQuery.BaseQuery_TransportRouteListProfile,
                TransportRouteSQLQuery.CountQuery_TransportRouteListProfile,
                orderBy: "TransportRoute.Id",
                tableAlias: "TransportRoute",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<TransportRouteListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateTransportRoute(TransportRouteModel transportroute)
        {
            transportroute.CREATEDBY = _userInfo.UserId;
            transportroute.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(TransportRouteSQLQuery.Create, transportroute);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create TransportRoute" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateTransportRoute(TransportRouteModel transportroute)
        {
            transportroute.MODIFIEDBY = _userInfo.UserId;
            transportroute.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(TransportRouteSQLQuery.Update, transportroute);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = transportroute.ID,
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

        public async Task<bool> DeleteTransportRoute(Int32 transportroute)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(TransportRouteSQLQuery.Delete, new { Id = transportroute });
            return rows > 0;
        }

        #endregion

        #region Post & Put for TransportRouteForm
        public async Task<CreationResponseModel<Int32>> CreateTransportRouteForm(TransportRouteModel transportroute)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(TransportRouteSQLQuery.CreateTransportRouteForm, transportroute);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateTransportRouteForm(TransportRouteModel transportroute)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(TransportRouteSQLQuery.UpdateTransportRouteForm, transportroute);
             return new CreationResponseModel<Int32>{Id=transportroute.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<TransportRouteReferenceResponse>> GetTransportRouteAllControlReferencesAsync(Int32 transportrouteId)
         {
             using var connection = _context.CreateConnection();
             var response = new TransportRouteReferenceResponse
             {
                TransportRouteId = transportrouteId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("TransportPass","RouteId","TransportRoute","RouteName","Assigned Route","TransportPassForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @transportrouteId";

               var values = (await connection.QueryAsync<string>(sql, new { transportrouteId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @transportrouteId";

               var values = (await connection.QueryAsync<string>(sql, new { transportrouteId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<TransportRouteReferenceResponse> { response };
         }
         private static void InitResponseBuckets(TransportRouteReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<TransportRouteReferenceResponse>> GetTransportRouteReferencesAsync(Int32 transportrouteId)
        {
            var allResponses = new List<TransportRouteReferenceResponse>();

            var checkboxResponses = await GetTransportRouteAllControlReferencesAsync(transportrouteId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetTransportRouteAllControlReferencesAsync(transportrouteId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
