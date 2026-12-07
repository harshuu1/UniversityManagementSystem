using MediatR;
using Interfaces;
using Entities.Models.SystemNotification;
using Application.Modules.SystemNotification.Queries;

namespace Application.Modules.SystemNotification.Handlers
{
    public class GetAllSystemNotificationsHandler(ISystemNotification context, IFieldPermission fieldPermission) : IRequestHandler<GetAllSystemNotificationsQuery, IEnumerable<SystemNotificationModel>>
    {
        private readonly ISystemNotification _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<SystemNotificationModel>> Handle(GetAllSystemNotificationsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllSystemNotification()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "SystemNotification");
            return items;
        }
    }
}
