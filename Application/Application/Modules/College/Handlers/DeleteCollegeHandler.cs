using MediatR;
using Interfaces;
using Application.Modules.College.Commands;

namespace Application.Modules.College.Handlers
{
    public class DeleteCollegeHandler(ICollege context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteCollegeCommand, bool>
    {
        private readonly ICollege _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteCollegeCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("College", request.Id.ToString()!);
            var existingForAudit = await _context.GetCollegeById(request.Id);
            var deleted = await _context.DeleteCollege(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("College", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("College", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
