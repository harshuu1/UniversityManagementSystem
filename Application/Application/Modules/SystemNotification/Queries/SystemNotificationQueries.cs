using DTOs.SystemNotification;
using Entities.Models.SystemNotification;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.SystemNotification.Queries
{
     public sealed record GetAllSystemNotificationsQuery() : IRequest<IEnumerable<SystemNotificationModel>>;
     public sealed record GetSystemNotificationByIdQuery(Int32 Id) : IRequest<SystemNotificationModel?>;
     public sealed record GetSystemNotificationQuery(Request Request) : IRequest<Response>;
     public sealed record GetSystemNotificationListProfileQuery(Request Request) : IRequest<Response>;
}
