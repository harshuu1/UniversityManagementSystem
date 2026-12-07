using MediatR;
using Interfaces;
using Application.Modules.AccreditationFramework.Commands;

namespace Application.Modules.AccreditationFramework.Handlers
{
    public class DeleteAccreditationFrameworkHandler(IAccreditationFramework context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteAccreditationFrameworkCommand, bool>
    {
        private readonly IAccreditationFramework _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteAccreditationFrameworkCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("AccreditationFramework", request.Id.ToString()!);
            var existingForAudit = await _context.GetAccreditationFrameworkById(request.Id);
            var deleted = await _context.DeleteAccreditationFramework(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("AccreditationFramework", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("AccreditationFramework", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
