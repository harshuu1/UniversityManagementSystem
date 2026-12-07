using MediatR;
using Interfaces;
using Application.Modules.SystemNotification.Queries;
using Entities.Models.Response;

namespace Application.Modules.SystemNotification.Handlers
{
    public class GetSystemNotificationHandler(ISystemNotification context) : IRequestHandler<GetSystemNotificationQuery, Response>
    {
        private readonly ISystemNotification _context = context;

        public async Task<Response> Handle(GetSystemNotificationQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetSystemNotification(request.Request);
            return result;
        }
    }
}
