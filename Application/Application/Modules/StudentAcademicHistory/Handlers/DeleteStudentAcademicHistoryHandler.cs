using MediatR;
using Interfaces;
using Application.Modules.StudentAcademicHistory.Commands;

namespace Application.Modules.StudentAcademicHistory.Handlers
{
    public class DeleteStudentAcademicHistoryHandler(IStudentAcademicHistory context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteStudentAcademicHistoryCommand, bool>
    {
        private readonly IStudentAcademicHistory _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteStudentAcademicHistoryCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("StudentAcademicHistory", request.Id.ToString()!);
            var existingForAudit = await _context.GetStudentAcademicHistoryById(request.Id);
            var deleted = await _context.DeleteStudentAcademicHistory(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("StudentAcademicHistory", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("StudentAcademicHistory", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
