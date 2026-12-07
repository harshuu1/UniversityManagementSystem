using MediatR;
using Interfaces;
using Application.Modules.AcademicSubject.Commands;

namespace Application.Modules.AcademicSubject.Handlers
{
    public class DeleteAcademicSubjectHandler(IAcademicSubject context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteAcademicSubjectCommand, bool>
    {
        private readonly IAcademicSubject _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteAcademicSubjectCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("AcademicSubject", request.Id.ToString()!);
            var existingForAudit = await _context.GetAcademicSubjectById(request.Id);
            var deleted = await _context.DeleteAcademicSubject(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("AcademicSubject", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("AcademicSubject", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
