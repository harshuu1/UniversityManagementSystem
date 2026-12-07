using MediatR;
using Interfaces;
using Application.Modules.AlumniProfile.Commands;

namespace Application.Modules.AlumniProfile.Handlers
{
    public class DeleteAlumniProfileHandler(IAlumniProfile context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteAlumniProfileCommand, bool>
    {
        private readonly IAlumniProfile _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteAlumniProfileCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("AlumniProfile", request.Id.ToString()!);
            var existingForAudit = await _context.GetAlumniProfileById(request.Id);
            var deleted = await _context.DeleteAlumniProfile(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("AlumniProfile", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("AlumniProfile", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
