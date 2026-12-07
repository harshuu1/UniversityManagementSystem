using Entities.Models.Notification;
using MediatR;
using static Application.Modules.Notification.Queries.NotificationQueries;
using INotificationService = Interfaces.INotification;

namespace Application.Modules.Notification.Handler
{
    public class GetAllNotificationsHandler(INotificationService repository): IRequestHandler<GetAllNotificationsQuery, List<NotificationModel>>
    {
        private readonly INotificationService _repository = repository;

        public async Task<List<NotificationModel>> Handle(GetAllNotificationsQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetAll();
        }
    }
}
