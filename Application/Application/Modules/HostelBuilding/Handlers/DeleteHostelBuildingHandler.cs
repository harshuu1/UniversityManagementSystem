using MediatR;
using Interfaces;
using Application.Modules.HostelBuilding.Commands;

namespace Application.Modules.HostelBuilding.Handlers
{
    public class DeleteHostelBuildingHandler(IHostelBuilding context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteHostelBuildingCommand, bool>
    {
        private readonly IHostelBuilding _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteHostelBuildingCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("HostelBuilding", request.Id.ToString()!);
            var existingForAudit = await _context.GetHostelBuildingById(request.Id);
            var deleted = await _context.DeleteHostelBuilding(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("HostelBuilding", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("HostelBuilding", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
