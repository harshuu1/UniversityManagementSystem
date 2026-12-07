using MediatR;
using Interfaces;
using Application.Modules.ExamMarksEntry.Commands;

namespace Application.Modules.ExamMarksEntry.Handlers
{
    public class DeleteExamMarksEntryHandler(IExamMarksEntry context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteExamMarksEntryCommand, bool>
    {
        private readonly IExamMarksEntry _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteExamMarksEntryCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("ExamMarksEntry", request.Id.ToString()!);
            var existingForAudit = await _context.GetExamMarksEntryById(request.Id);
            var deleted = await _context.DeleteExamMarksEntry(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("ExamMarksEntry", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("ExamMarksEntry", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
