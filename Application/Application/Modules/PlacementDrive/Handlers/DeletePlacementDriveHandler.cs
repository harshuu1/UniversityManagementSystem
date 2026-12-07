using MediatR;
using Interfaces;
using Application.Modules.PlacementDrive.Commands;

namespace Application.Modules.PlacementDrive.Handlers
{
    public class DeletePlacementDriveHandler(IPlacementDrive context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeletePlacementDriveCommand, bool>
    {
        private readonly IPlacementDrive _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeletePlacementDriveCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("PlacementDrive", request.Id.ToString()!);
            var existingForAudit = await _context.GetPlacementDriveById(request.Id);
            var deleted = await _context.DeletePlacementDrive(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("PlacementDrive", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("PlacementDrive", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
