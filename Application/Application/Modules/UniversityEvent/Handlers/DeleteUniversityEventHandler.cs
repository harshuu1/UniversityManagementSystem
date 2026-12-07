using MediatR;
using Interfaces;
using Application.Modules.UniversityEvent.Commands;

namespace Application.Modules.UniversityEvent.Handlers
{
    public class DeleteUniversityEventHandler(IUniversityEvent context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteUniversityEventCommand, bool>
    {
        private readonly IUniversityEvent _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteUniversityEventCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("UniversityEvent", request.Id.ToString()!);
            var existingForAudit = await _context.GetUniversityEventById(request.Id);
            var deleted = await _context.DeleteUniversityEvent(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("UniversityEvent", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("UniversityEvent", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
