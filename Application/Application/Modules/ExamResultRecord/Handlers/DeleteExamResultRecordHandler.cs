using MediatR;
using Interfaces;
using Application.Modules.ExamResultRecord.Commands;

namespace Application.Modules.ExamResultRecord.Handlers
{
    public class DeleteExamResultRecordHandler(IExamResultRecord context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteExamResultRecordCommand, bool>
    {
        private readonly IExamResultRecord _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteExamResultRecordCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("ExamResultRecord", request.Id.ToString()!);
            var existingForAudit = await _context.GetExamResultRecordById(request.Id);
            var deleted = await _context.DeleteExamResultRecord(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("ExamResultRecord", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("ExamResultRecord", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
