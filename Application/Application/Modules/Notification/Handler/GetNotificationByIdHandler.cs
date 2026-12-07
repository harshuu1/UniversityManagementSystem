using DTOs.Notification;
using Entities.Models.Notification;
using MediatR;
using static Application.Modules.Notification.Queries.NotificationQueries;
using INotificationService = Interfaces.INotification;

namespace Application.Modules.Notification.Handler
{
    public class GetNotificationByIdHandler(INotificationService repository): IRequestHandler<GetNotificationByIdQuery, NotificationDto?>
    {
        private readonly INotificationService _repository = repository;

        public async Task<NotificationDto?> Handle(GetNotificationByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetById(request.Id);
        }
    }
}
