using MediatR;
using Interfaces;
using Application.Modules.HostelRoomAllocation.Commands;

namespace Application.Modules.HostelRoomAllocation.Handlers
{
    public class DeleteHostelRoomAllocationHandler(IHostelRoomAllocation context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteHostelRoomAllocationCommand, bool>
    {
        private readonly IHostelRoomAllocation _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteHostelRoomAllocationCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("HostelRoomAllocation", request.Id.ToString()!);
            var existingForAudit = await _context.GetHostelRoomAllocationById(request.Id);
            var deleted = await _context.DeleteHostelRoomAllocation(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("HostelRoomAllocation", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("HostelRoomAllocation", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
