using MediatR;
using static Application.Modules.Notification.Commands.NotificationCommands;
using INotificationService = Interfaces.INotification;

namespace Application.Modules.Notification.Handler
{
    public class DeleteNotificationHandler(INotificationService repository) : IRequestHandler<DeleteNotificationCommand, bool>
    {
        private readonly INotificationService _repository = repository;

        public async Task<bool> Handle(DeleteNotificationCommand request, CancellationToken cancellationToken)
        {
                return await _repository.Delete(request.Id);
        }
    }
}
