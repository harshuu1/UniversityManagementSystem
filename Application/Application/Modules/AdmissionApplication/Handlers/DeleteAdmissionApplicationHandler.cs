using MediatR;
using Interfaces;
using Application.Modules.AdmissionApplication.Commands;

namespace Application.Modules.AdmissionApplication.Handlers
{
    public class DeleteAdmissionApplicationHandler(IAdmissionApplication context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteAdmissionApplicationCommand, bool>
    {
        private readonly IAdmissionApplication _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteAdmissionApplicationCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("AdmissionApplication", request.Id.ToString()!);
            var existingForAudit = await _context.GetAdmissionApplicationById(request.Id);
            var deleted = await _context.DeleteAdmissionApplication(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("AdmissionApplication", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("AdmissionApplication", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
