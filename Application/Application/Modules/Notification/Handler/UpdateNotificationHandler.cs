using AutoMapper;
using Entities.Models.Notification;
using MediatR;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.Notification.Commands.NotificationCommands;
using INotificationRepo = Interfaces.INotification; 

namespace Application.Modules.Notification.Handler
{
    public class UpdateNotificationHandler(INotificationRepo repository , IMapper mapper) : IRequestHandler<UpdateNotificationCommand, bool>
    {
        private readonly INotificationRepo _repository = repository;
        private readonly IMapper _mapper = mapper;

        public async Task<bool> Handle(UpdateNotificationCommand request, CancellationToken cancellationToken)
        {

            if (await _repository.IsNotificationExistsAsync(request.Notification.NotificationTitle,request.Notification.ID))
            {
                throw new ValidationException(
                    $"Notification with name '{request.Notification.NotificationTitle}' already exists."
                );
            }

            //return await _repository.Update(request.Notification);
            var Notification = _mapper.Map<NotificationModel>(request.Notification);
            return await _repository.Update(Notification);
        }
    }
}
