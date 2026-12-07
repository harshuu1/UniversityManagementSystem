using MediatR;
using Interfaces;
using Application.Modules.LibraryBook.Commands;

namespace Application.Modules.LibraryBook.Handlers
{
    public class DeleteLibraryBookHandler(ILibraryBook context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteLibraryBookCommand, bool>
    {
        private readonly ILibraryBook _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteLibraryBookCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("LibraryBook", request.Id.ToString()!);
            var existingForAudit = await _context.GetLibraryBookById(request.Id);
            var deleted = await _context.DeleteLibraryBook(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("LibraryBook", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("LibraryBook", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
