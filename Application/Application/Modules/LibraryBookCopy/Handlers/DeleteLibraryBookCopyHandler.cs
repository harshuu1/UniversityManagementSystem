using MediatR;
using Interfaces;
using Application.Modules.LibraryBookCopy.Commands;

namespace Application.Modules.LibraryBookCopy.Handlers
{
    public class DeleteLibraryBookCopyHandler(ILibraryBookCopy context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteLibraryBookCopyCommand, bool>
    {
        private readonly ILibraryBookCopy _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteLibraryBookCopyCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("LibraryBookCopy", request.Id.ToString()!);
            var existingForAudit = await _context.GetLibraryBookCopyById(request.Id);
            var deleted = await _context.DeleteLibraryBookCopy(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("LibraryBookCopy", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("LibraryBookCopy", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
