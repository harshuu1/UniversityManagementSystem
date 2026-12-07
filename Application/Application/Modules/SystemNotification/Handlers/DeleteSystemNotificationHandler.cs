using MediatR;
using Interfaces;
using Application.Modules.SystemNotification.Commands;

namespace Application.Modules.SystemNotification.Handlers
{
    public class DeleteSystemNotificationHandler(ISystemNotification context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteSystemNotificationCommand, bool>
    {
        private readonly ISystemNotification _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteSystemNotificationCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("SystemNotification", request.Id.ToString()!);
            var existingForAudit = await _context.GetSystemNotificationById(request.Id);
            var deleted = await _context.DeleteSystemNotification(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("SystemNotification", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("SystemNotification", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
