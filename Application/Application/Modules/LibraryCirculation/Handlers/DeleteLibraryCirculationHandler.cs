using MediatR;
using Interfaces;
using Application.Modules.LibraryCirculation.Commands;

namespace Application.Modules.LibraryCirculation.Handlers
{
    public class DeleteLibraryCirculationHandler(ILibraryCirculation context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteLibraryCirculationCommand, bool>
    {
        private readonly ILibraryCirculation _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteLibraryCirculationCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("LibraryCirculation", request.Id.ToString()!);
            var existingForAudit = await _context.GetLibraryCirculationById(request.Id);
            var deleted = await _context.DeleteLibraryCirculation(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("LibraryCirculation", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("LibraryCirculation", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
