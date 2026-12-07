using MediatR;
using Interfaces;
using DTOs.SystemNotification;
using Application.Modules.SystemNotification.Queries;
using Entities.Models.SystemNotification;

namespace Application.Modules.SystemNotification.Handlers
{
    public class GetSystemNotificationByIdHandler(ISystemNotification context, IFieldPermission fieldPermission) : IRequestHandler<GetSystemNotificationByIdQuery, SystemNotificationModel?>
    {
        private readonly ISystemNotification _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<SystemNotificationModel?> Handle(GetSystemNotificationByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetSystemNotificationById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "SystemNotification");
            return item;
        }
    }
}
