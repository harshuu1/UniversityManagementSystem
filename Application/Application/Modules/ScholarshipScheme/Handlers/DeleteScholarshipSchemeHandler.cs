using MediatR;
using Interfaces;
using Application.Modules.ScholarshipScheme.Commands;

namespace Application.Modules.ScholarshipScheme.Handlers
{
    public class DeleteScholarshipSchemeHandler(IScholarshipScheme context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteScholarshipSchemeCommand, bool>
    {
        private readonly IScholarshipScheme _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteScholarshipSchemeCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("ScholarshipScheme", request.Id.ToString()!);
            var existingForAudit = await _context.GetScholarshipSchemeById(request.Id);
            var deleted = await _context.DeleteScholarshipScheme(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("ScholarshipScheme", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("ScholarshipScheme", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
