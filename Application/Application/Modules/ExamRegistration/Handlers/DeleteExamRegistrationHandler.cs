using MediatR;
using Interfaces;
using Application.Modules.ExamRegistration.Commands;

namespace Application.Modules.ExamRegistration.Handlers
{
    public class DeleteExamRegistrationHandler(IExamRegistration context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteExamRegistrationCommand, bool>
    {
        private readonly IExamRegistration _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteExamRegistrationCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("ExamRegistration", request.Id.ToString()!);
            var existingForAudit = await _context.GetExamRegistrationById(request.Id);
            var deleted = await _context.DeleteExamRegistration(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("ExamRegistration", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("ExamRegistration", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
