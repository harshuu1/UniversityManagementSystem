using MediatR;
using Interfaces;
using Application.Modules.Campus.Commands;

namespace Application.Modules.Campus.Handlers
{
    public class DeleteCampusHandler(ICampus context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteCampusCommand, bool>
    {
        private readonly ICampus _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteCampusCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("Campus", request.Id.ToString()!);
            var existingForAudit = await _context.GetCampusById(request.Id);
            var deleted = await _context.DeleteCampus(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("Campus", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("Campus", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
