using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.GrievanceTicket;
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
using Application.Modules.GrievanceTicket.Queries;
using Entities.Models.Auth;

using DTOs.GrievanceTicket.List;
using Services.Helper;
namespace Repositories
{
    public class GrievanceTicketRepository(DbContext context, UserInfo userInfo) : IGrievanceTicket
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<GrievanceTicketModel?> GetGrievanceTicketById(Int32  grievanceticket)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(GrievanceTicketSQLQuery.GetById, "GrievanceTicket", userPlantId) : GrievanceTicketSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<GrievanceTicketModel?>(sqlById, new { Id = grievanceticket, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<GrievanceTicketModel>> GetAllGrievanceTicket()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(GrievanceTicketSQLQuery.Get, "GrievanceTicket", userPlantId) : GrievanceTicketSQLQuery.Get;
               var result= await connection.QueryAsync<GrievanceTicketModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetGrievanceTicket(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "GrievanceTicket.Id",
                ["PlantId_Campus"] = "Campus_alias1.CampusName",
                ["StudentId_StudentProfile"] = "StudentProfile_alias2.FullName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[GrievanceTicket].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                GrievanceTicketSQLQuery.BaseQuery,
                GrievanceTicketSQLQuery.CountQuery,
                orderBy: "GrievanceTicket.Id",
                tableAlias: "GrievanceTicket",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<GrievanceTicketModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetGrievanceTicket_GrievanceTicketListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "GrievanceTicket.Id",
                ["PlantId_Campus"] = "Campus_alias1.CampusName",
                ["StudentId_StudentProfile"] = "StudentProfile_alias2.FullName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[GrievanceTicket].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                GrievanceTicketSQLQuery.BaseQuery_GrievanceTicketListProfile,
                GrievanceTicketSQLQuery.CountQuery_GrievanceTicketListProfile,
                orderBy: "GrievanceTicket.Id",
                tableAlias: "GrievanceTicket",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<GrievanceTicketListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateGrievanceTicket(GrievanceTicketModel grievanceticket)
        {
            grievanceticket.CREATEDBY = _userInfo.UserId;
            grievanceticket.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(grievanceticket, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(GrievanceTicketSQLQuery.Create, grievanceticket);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create GrievanceTicket" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateGrievanceTicket(GrievanceTicketModel grievanceticket)
        {
            grievanceticket.MODIFIEDBY = _userInfo.UserId;
            grievanceticket.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(GrievanceTicketSQLQuery.GetById, "GrievanceTicket", userPlantId), new { Id = grievanceticket.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(grievanceticket, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(GrievanceTicketSQLQuery.Update, grievanceticket);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = grievanceticket.ID,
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

        public async Task<bool> DeleteGrievanceTicket(Int32 grievanceticket)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(GrievanceTicketSQLQuery.Delete, "", userPlantId) : GrievanceTicketSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = grievanceticket, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for GrievanceTicketForm
        public async Task<CreationResponseModel<Int32>> CreateGrievanceTicketForm(GrievanceTicketModel grievanceticket)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(grievanceticket, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(GrievanceTicketSQLQuery.CreateGrievanceTicketForm, grievanceticket);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateGrievanceTicketForm(GrievanceTicketModel grievanceticket)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(GrievanceTicketSQLQuery.GetById, "GrievanceTicket", userPlantId), new { Id = grievanceticket.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(grievanceticket, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(GrievanceTicketSQLQuery.UpdateGrievanceTicketForm, grievanceticket);
             return new CreationResponseModel<Int32>{Id=grievanceticket.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<GrievanceTicketReferenceResponse>> GetGrievanceTicketReferencesAsync(Int32 grievanceticketId)
        {
            var allResponses = new List<GrievanceTicketReferenceResponse>();

            return allResponses;
        }

        #endregion

    }
}
