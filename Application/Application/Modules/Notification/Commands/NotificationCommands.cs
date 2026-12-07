using DTOs.Notification;
using Entities.Models.Notification;
using MediatR;

namespace Application.Modules.Notification.Commands
{
    public static class NotificationCommands
    {
        // Create Notification
        public sealed record CreateNotificationCommand(NotificationDto Notification) : IRequest<int>;
        // Update Notification
        public record UpdateNotificationCommand(NotificationDto Notification) : IRequest<bool>;

        // Delete Notification
        public sealed record DeleteNotificationCommand(int Id) : IRequest<bool>;
    }
}
