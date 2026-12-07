using MediatR;
using Interfaces;
using Application.Modules.StudentProfile.Commands;

namespace Application.Modules.StudentProfile.Handlers
{
    public class DeleteStudentProfileHandler(IStudentProfile context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteStudentProfileCommand, bool>
    {
        private readonly IStudentProfile _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteStudentProfileCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("StudentProfile", request.Id.ToString()!);
            var existingForAudit = await _context.GetStudentProfileById(request.Id);
            var deleted = await _context.DeleteStudentProfile(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("StudentProfile", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("StudentProfile", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
