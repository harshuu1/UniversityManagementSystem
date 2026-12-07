using MediatR;
using Interfaces;
using Application.Modules.SystemNotification.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.SystemNotification.Handlers
{
    public class UpdateSystemNotificationHandler(ISystemNotification context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateSystemNotificationCommand, CreationResponseModel<Int32>>
    {
        private readonly ISystemNotification _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateSystemNotificationCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("SystemNotification", request.SystemNotification.ID.ToString()!);
            var existingForPerms = await _context.GetSystemNotificationById(request.SystemNotification.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.SystemNotification, existingForPerms, "SystemNotification");
            var result = await _context.UpdateSystemNotification(request.SystemNotification);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("SystemNotification", request.SystemNotification.ID.ToString()!, existingForPerms, request.SystemNotification);
            }
            return result!;
        }
    }
}
