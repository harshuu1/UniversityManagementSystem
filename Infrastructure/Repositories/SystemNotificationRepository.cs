using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.SystemNotification;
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
using Application.Modules.SystemNotification.Queries;
using Entities.Models.Auth;

using DTOs.SystemNotification.List;
using Services.Helper;
namespace Repositories
{
    public class SystemNotificationRepository(DbContext context, UserInfo userInfo) : ISystemNotification
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region SystemNotification_TargetCampuses Mapping Methods

        public async Task DeleteSystemNotification_TargetCampusesMappingsBySystemNotificationId(Int32 systemnotificationId)
        {
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(SystemNotificationSQLQuery.DeleteSystemNotification_TargetCampusesMappingsBySystemNotificationId, new { SystemNotificationID = systemnotificationId });
        }

        public async Task SaveSystemNotification_TargetCampusesMappings(List<SystemNotification_TargetCampusesModel> mappings)
        {
            if (mappings == null || !mappings.Any()) return;
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(SystemNotificationSQLQuery.InsertSystemNotification_TargetCampusesMappings, mappings);
        }

        #endregion


        #region GET

        public async Task<SystemNotificationModel?> GetSystemNotificationById(Int32  systemnotification)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<SystemNotificationModel?>(SystemNotificationSQLQuery.GetById, new { Id = systemnotification });


                return result;
        }
        public async Task<List<SystemNotificationModel>> GetAllSystemNotification()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<SystemNotificationModel>(SystemNotificationSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetSystemNotification(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "SystemNotification.Id",
                ["TargetCampuses_Campus"] = "TargetCampuses_ms_values.TargetCampuses_ms",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                SystemNotificationSQLQuery.BaseQuery,
                SystemNotificationSQLQuery.CountQuery,
                orderBy: "SystemNotification.Id",
                tableAlias: "SystemNotification",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<SystemNotificationModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetSystemNotification_SystemNotificationListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "SystemNotification.Id",
                ["TargetCampuses_Campus"] = "TargetCampuses_ms_values.TargetCampuses_ms",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                SystemNotificationSQLQuery.BaseQuery_SystemNotificationListProfile,
                SystemNotificationSQLQuery.CountQuery_SystemNotificationListProfile,
                orderBy: "SystemNotification.Id",
                tableAlias: "SystemNotification",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<SystemNotificationListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateSystemNotification(SystemNotificationModel systemnotification)
        {
            systemnotification.CREATEDBY = _userInfo.UserId;
            systemnotification.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(SystemNotificationSQLQuery.Create, systemnotification);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create SystemNotification" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateSystemNotification(SystemNotificationModel systemnotification)
        {
            systemnotification.MODIFIEDBY = _userInfo.UserId;
            systemnotification.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(SystemNotificationSQLQuery.Update, systemnotification);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = systemnotification.ID,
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

        public async Task<bool> DeleteSystemNotification(Int32 systemnotification)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(SystemNotificationSQLQuery.Delete, new { Id = systemnotification });
            return rows > 0;
        }

        #endregion

        #region Post & Put for SystemNotificationForm
        public async Task<CreationResponseModel<Int32>> CreateSystemNotificationForm(SystemNotificationModel systemnotification)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(SystemNotificationSQLQuery.CreateSystemNotificationForm, systemnotification);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateSystemNotificationForm(SystemNotificationModel systemnotification)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(SystemNotificationSQLQuery.UpdateSystemNotificationForm, systemnotification);
             return new CreationResponseModel<Int32>{Id=systemnotification.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<SystemNotificationReferenceResponse>> GetSystemNotificationReferencesAsync(Int32 systemnotificationId)
        {
            var allResponses = new List<SystemNotificationReferenceResponse>();

            return allResponses;
        }

        #endregion

    }
}
