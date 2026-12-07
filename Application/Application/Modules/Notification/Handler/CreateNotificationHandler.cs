using AutoMapper;
using DTOs.Notification;
using Entities.Models.Link;
using Entities.Models.Notification;
using MediatR;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.Notification.Commands.NotificationCommands;

namespace Application.Modules.Notification.Handler
{
    public class CreateNotificationHandler(Interfaces.INotification repository, IMapper mapper) : IRequestHandler<CreateNotificationCommand, int>
    {
        private readonly Interfaces.INotification _repository = repository;
        private readonly IMapper _mapper = mapper;

        public async Task<int> Handle(CreateNotificationCommand request, CancellationToken cancellationToken)
        {

            if (await _repository.IsNotificationExistsAsync(request.Notification.NotificationTitle, 0))
            {
                throw new ValidationException(
                    $"Notification with name '{request.Notification.NotificationTitle}' already exists."
                );
            }

            //return await _repository.Create(request.Notification);
            var Notification = _mapper.Map<NotificationModel>(request.Notification);
            return await _repository.Create(Notification);
        }
    }
}
