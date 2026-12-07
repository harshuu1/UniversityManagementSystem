using DTOs.Notification;
using Entities.Models.Notification;
using Entities.Models.Request;
using Entities.Models.Response;

namespace Interfaces
{
    public interface INotification
    {

        Task<List<NotificationModel>> GetAll();
        Task<Response> GetPagedListAsync(Request request, bool isActive);
        Task<NotificationDto?> GetById(int id);  
        Task<List<object>> GetUsage(int notificationId);
        Task<List<NotificationModel>> GetActiveForToday(int dashboardId);
        Task<bool> IsNotificationExistsAsync(string notificationTitle, int id);
        Task<int> Create(NotificationModel notification);
        Task<bool> Update(NotificationModel notification);
        Task<bool> Delete(int id);
        Task<int> Create(NotificationDto notification);
    }
}
