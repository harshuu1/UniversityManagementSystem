using Entities.Models.Response;
using MediatR;
using static Application.Modules.Notification.Queries.NotificationQueries;
using INotificationService = Interfaces.INotification;

namespace Application.Modules.Notification.Handler
{
    public class GetAllNotificationPagedHandler(INotificationService repository): IRequestHandler<GetAllNotificationPagedQuery, Response>
    {
        private readonly INotificationService _repository = repository;

        public async Task<Response> Handle(GetAllNotificationPagedQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetPagedListAsync(request.Request, request.isActive);
        }
    }
}
