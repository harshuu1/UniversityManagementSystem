using Entities.Models.SystemNotification;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.SystemNotification.CardView;

namespace Application.Modules.SystemNotification.Commands
{
     public sealed record CreateSystemNotificationCommand(SystemNotificationModel SystemNotification) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateSystemNotificationCommand(SystemNotificationModel SystemNotification) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteSystemNotificationCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateSystemNotificationFormCommand(SystemNotificationCardViewProfileDTO systemnotification) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateSystemNotificationFormCommand(SystemNotificationCardViewProfileDTO systemnotification) : IRequest<CreationResponseModel<Int32>>;
}
