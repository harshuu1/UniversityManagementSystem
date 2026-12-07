using MediatR;
using Interfaces;
using Application.Modules.SystemNotification.Queries;
using Entities.Models.Response;

namespace Application.Modules.SystemNotification.Handlers
{
    public class GetSystemNotificationListProfileHandler(ISystemNotification context) : IRequestHandler<GetSystemNotificationListProfileQuery, Response>
    {
        private readonly ISystemNotification _context = context;

        public async Task<Response> Handle(GetSystemNotificationListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetSystemNotification_SystemNotificationListProfile(request.Request);
            return result;
        }
    }
}
