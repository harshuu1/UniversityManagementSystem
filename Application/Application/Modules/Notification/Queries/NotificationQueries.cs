using DocumentFormat.OpenXml.Wordprocessing;
using DTOs.Notification;
using Entities.Models.Notification;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.Notification.Queries
{
    public static class NotificationQueries
    {

        // Get All Notifications
        public sealed record GetAllNotificationsQuery() : IRequest<List<NotificationModel>>;

        // Get Notification by ID
        public sealed record GetNotificationByIdQuery(int Id) : IRequest<NotificationDto?>;

        // Get All Notifications (Server Side Pagination)
        public sealed record GetAllNotificationPagedQuery(Request Request, bool isActive) : IRequest<Response>;

        // Get Notification Usage in Dashboard Profiles
        public sealed record GetNotificationUsageQuery(int NotificationId) : IRequest<List<object>>;

    }
}
