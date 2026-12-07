using MediatR;
using Interfaces;
using Application.Modules.University.Commands;

namespace Application.Modules.University.Handlers
{
    public class DeleteUniversityHandler(IUniversity context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteUniversityCommand, bool>
    {
        private readonly IUniversity _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteUniversityCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("University", request.Id.ToString()!);
            var existingForAudit = await _context.GetUniversityById(request.Id);
            var deleted = await _context.DeleteUniversity(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("University", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("University", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
