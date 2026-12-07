using MediatR;
using Interfaces;
using Application.Modules.CurriculumSubject.Commands;

namespace Application.Modules.CurriculumSubject.Handlers
{
    public class DeleteCurriculumSubjectHandler(ICurriculumSubject context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteCurriculumSubjectCommand, bool>
    {
        private readonly ICurriculumSubject _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteCurriculumSubjectCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("CurriculumSubject", request.Id.ToString()!);
            var existingForAudit = await _context.GetCurriculumSubjectById(request.Id);
            var deleted = await _context.DeleteCurriculumSubject(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("CurriculumSubject", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("CurriculumSubject", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
