using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.PlacementOffer;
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
using Application.Modules.PlacementOffer.Queries;
using Entities.Models.Auth;

using DTOs.PlacementOffer.List;
using Services.Helper;
namespace Repositories
{
    public class PlacementOfferRepository(DbContext context, UserInfo userInfo) : IPlacementOffer
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<PlacementOfferModel?> GetPlacementOfferById(Int32  placementoffer)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<PlacementOfferModel?>(PlacementOfferSQLQuery.GetById, new { Id = placementoffer });


                return result;
        }
        public async Task<List<PlacementOfferModel>> GetAllPlacementOffer()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<PlacementOfferModel>(PlacementOfferSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetPlacementOffer(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "PlacementOffer.Id",
                ["PlacementDriveId_PlacementDrive"] = "PlacementDrive_alias1.DriveCode",
                ["StudentId_StudentProfile"] = "StudentProfile_alias2.FullName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                PlacementOfferSQLQuery.BaseQuery,
                PlacementOfferSQLQuery.CountQuery,
                orderBy: "PlacementOffer.Id",
                tableAlias: "PlacementOffer",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<PlacementOfferModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetPlacementOffer_PlacementOfferListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "PlacementOffer.Id",
                ["PlacementDriveId_PlacementDrive"] = "PlacementDrive_alias1.DriveCode",
                ["StudentId_StudentProfile"] = "StudentProfile_alias2.FullName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                PlacementOfferSQLQuery.BaseQuery_PlacementOfferListProfile,
                PlacementOfferSQLQuery.CountQuery_PlacementOfferListProfile,
                orderBy: "PlacementOffer.Id",
                tableAlias: "PlacementOffer",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<PlacementOfferListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreatePlacementOffer(PlacementOfferModel placementoffer)
        {
            placementoffer.CREATEDBY = _userInfo.UserId;
            placementoffer.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(PlacementOfferSQLQuery.Create, placementoffer);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create PlacementOffer" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdatePlacementOffer(PlacementOfferModel placementoffer)
        {
            placementoffer.MODIFIEDBY = _userInfo.UserId;
            placementoffer.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(PlacementOfferSQLQuery.Update, placementoffer);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = placementoffer.ID,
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

        public async Task<bool> DeletePlacementOffer(Int32 placementoffer)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(PlacementOfferSQLQuery.Delete, new { Id = placementoffer });
            return rows > 0;
        }

        #endregion

        #region Post & Put for PlacementOfferForm
        public async Task<CreationResponseModel<Int32>> CreatePlacementOfferForm(PlacementOfferModel placementoffer)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(PlacementOfferSQLQuery.CreatePlacementOfferForm, placementoffer);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdatePlacementOfferForm(PlacementOfferModel placementoffer)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(PlacementOfferSQLQuery.UpdatePlacementOfferForm, placementoffer);
             return new CreationResponseModel<Int32>{Id=placementoffer.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<PlacementOfferReferenceResponse>> GetPlacementOfferReferencesAsync(Int32 placementofferId)
        {
            var allResponses = new List<PlacementOfferReferenceResponse>();

            return allResponses;
        }

        #endregion

    }
}
