using MediatR;
using Interfaces;
using Application.Modules.SystemNotification.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.SystemNotification.Handlers
{
    public class CreateSystemNotificationHandler(ISystemNotification context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateSystemNotificationCommand, CreationResponseModel<Int32>>
    {
        private readonly ISystemNotification _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateSystemNotificationCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.SystemNotification, "SystemNotification");
            var result = await _context.CreateSystemNotification(request.SystemNotification);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "SystemNotification", result.Id.ToString()!, request.SystemNotification.CREATEDBY);
                await _auditLog.LogCreateAsync("SystemNotification", result.Id.ToString()!, request.SystemNotification);
            }
            return result!;
        }
    }
}
