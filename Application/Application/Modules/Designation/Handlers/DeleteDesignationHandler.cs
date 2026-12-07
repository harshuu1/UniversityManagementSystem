using MediatR;
using Interfaces;
using Application.Modules.Designation.Commands;

namespace Application.Modules.Designation.Handlers
{
    public class DeleteDesignationHandler(IDesignation context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteDesignationCommand, bool>
    {
        private readonly IDesignation _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteDesignationCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("Designation", request.Id.ToString()!);
            var existingForAudit = await _context.GetDesignationById(request.Id);
            var deleted = await _context.DeleteDesignation(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("Designation", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("Designation", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
