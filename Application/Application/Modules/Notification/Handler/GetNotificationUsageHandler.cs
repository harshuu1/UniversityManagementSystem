using MediatR;
using static Application.Modules.Notification.Queries.NotificationQueries;
using INotificationService = Interfaces.INotification;

namespace Application.Modules.Notification.Handler
{
    public class GetNotificationUsageHandler(INotificationService repository) : IRequestHandler<GetNotificationUsageQuery, List<object>>
    {
        private readonly INotificationService _repository = repository;

        public async Task<List<object>> Handle(GetNotificationUsageQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetUsage(request.NotificationId);
        }
    }
}
