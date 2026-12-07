using MediatR;
using Interfaces;
using Application.Modules.AdmissionSession.Commands;

namespace Application.Modules.AdmissionSession.Handlers
{
    public class DeleteAdmissionSessionHandler(IAdmissionSession context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteAdmissionSessionCommand, bool>
    {
        private readonly IAdmissionSession _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteAdmissionSessionCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("AdmissionSession", request.Id.ToString()!);
            var existingForAudit = await _context.GetAdmissionSessionById(request.Id);
            var deleted = await _context.DeleteAdmissionSession(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("AdmissionSession", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("AdmissionSession", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
