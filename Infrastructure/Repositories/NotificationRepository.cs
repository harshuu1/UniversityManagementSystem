using Dapper;
using Entities.Models.Notification;
using Entities.Models.Request;
using Entities.Models.Response;
using Interfaces;
using Services.Helper;
using static DapperDB.DapperDbContext;
using Application.Modules.Notification.Queries;
using DTOs.Notification;
using Entities.Models.Auth;
using Services;

namespace Repositories
{
    public class NotificationRepository(DbContext context, UserInfo userInfo, IDynamicQuery dynamicQuery) : INotification
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;
        private readonly IDynamicQuery _dynamicQuery = dynamicQuery;

        #endregion

        #region GET

        public async Task<Response> GetPagedListAsync(Request request, bool isActive)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["queryName"] = "P.Name",
                ["formName"] = "COALESCE(CF.Name, TD.Name)",
                ["reportName"] = "R.Name",
                ["notificationTitle"] = "N.NotificationTitle",
                ["notification"] = "N.Notification"
            };
            string sql = GridQueryBuilder.BuildGetAllQuery(request, NotificationSQLQuery.BaseQuery, NotificationSQLQuery.CountQuery, orderBy: "N.Id", fieldMappings: fieldMappings);
            using var connection = _context.CreateConnection();
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var data = await multi.ReadAsync<NotificationDto>();
            var total = await multi.ReadSingleAsync<int>();
            if (isActive) { var today = DateTime.UtcNow.Date; data = data.Where(n => string.IsNullOrWhiteSpace(n.RecurrenceRule) ? n.StartDate.Date == today : RecurrenceHelper.OccursOnDate(n.StartDate, n.RecurrenceRule, today)).ToList(); }
            return new Response(data.ToList(), [], total, false);
        }


        public async Task<NotificationDto?> GetById(int id)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<NotificationDto>(NotificationSQLQuery.GetNotificationById, new { Id = id });
        }


        public async Task<List<NotificationModel>> GetAll()
        {
            using var connection = _context.CreateConnection();
            var notifications = await connection.QueryAsync<NotificationModel>(NotificationSQLQuery.GetAllActiveNotifications);

            var today = DateTime.UtcNow.Date;
            var active = new List<NotificationModel>();

            foreach (var n in notifications)
            {
                bool occursToday = !string.IsNullOrEmpty(n.RecurrenceRule)
                    ? RecurrenceHelper.OccursOnDate(n.StartDate, n.RecurrenceRule, today)
                    : n.StartDate.Date == today;

                if (!occursToday) continue;

                try
                {
                    n.QueryCount = !string.IsNullOrEmpty(n.PredefinedQueryId)
                        ? await _dynamicQuery.ExecuteQueryCountAsync(n.PredefinedQueryId)
                        : 0;
                }
                catch
                {
                    n.QueryCount = 0;
                }

                active.Add(n);
            }

            return active;
        }

        public async Task<List<object>> GetUsage(int notificationId)
        {
            using var connection = _context.CreateConnection();

            var result = (await connection.QueryAsync<NotificationUsageModel>(
                NotificationSQLQuery.GetNotificationUsage,
                new { NotificationId = notificationId }
            )).ToList();

            int maxVisible = 3;

            if (result.Count > maxVisible)
            {
                int remaining = result.Count - maxVisible;
                var visibleList = result.Take(maxVisible).ToList();

                var output = visibleList
                    .Select(x => (object)new { x.DashboardProfileName })
                    .ToList();

                output.Add(new { DashboardProfileName = $"+{remaining} more..." });

                return output;
            }

            return result
                .Select(x => (object)new { x.DashboardProfileName })
                .ToList();
        }

        public async Task<List<NotificationModel>> GetActiveForToday(int dashboardId)
        {
            using var connection = _context.CreateConnection();

            var notifications = (await connection.QueryAsync<NotificationModel>( NotificationSQLQuery.GetNotificationsForDashboard,
                new { DashboardProfileId = dashboardId } )).ToList();

            var today = DateTime.UtcNow.Date;

            return notifications.Where(n =>
                    string.IsNullOrWhiteSpace(n.RecurrenceRule)
                        ? n.StartDate.Date == today
                        : RecurrenceHelper.OccursOnDate(n.StartDate, n.RecurrenceRule, today) 
                ).ToList();
        }

        /// Determines whether a Notification with the given name already exists.
        public async Task<bool> IsNotificationExistsAsync(string notificationTitle, int id)
        {
            using var connection = _context.CreateConnection();

            int count = await connection.ExecuteScalarAsync<int>(NotificationSQLQuery.CheckNotificationExists,new { NotificationTitle = notificationTitle, Id = id });

            return count > 0;
        }



        #endregion

        #region POST & PUT 

        public async Task<int> Create(NotificationModel notification)
        {
            //notification.CREATEDBY = _userInfo.UserId;
            //notification.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            return await connection.QuerySingleAsync<int>(NotificationSQLQuery.CreateNotification, notification);
        }

        public async Task<bool> Update(NotificationModel notification)
        {
            notification.MODIFIEDBY = _userInfo.UserId;
            notification.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(NotificationSQLQuery.UpdateNotification, notification);
            return rows > 0;
        }

        #endregion

        #region DELETE

        public async Task<bool> Delete(int id)
        {
            using var connection = _context.CreateConnection();

            int rows = await connection.ExecuteAsync(NotificationSQLQuery.DeleteNotification, new { Id = id });
            return rows > 0;
        }

        public Task<int> Create(NotificationDto notification)
        {
            throw new NotImplementedException();
        }

        #endregion

    }
}
