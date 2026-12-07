using MediatR;
using Interfaces;
using Application.Modules.ExamSession.Commands;

namespace Application.Modules.ExamSession.Handlers
{
    public class DeleteExamSessionHandler(IExamSession context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteExamSessionCommand, bool>
    {
        private readonly IExamSession _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteExamSessionCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("ExamSession", request.Id.ToString()!);
            var existingForAudit = await _context.GetExamSessionById(request.Id);
            var deleted = await _context.DeleteExamSession(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("ExamSession", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("ExamSession", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
