using MediatR;
using Interfaces;
using Application.Modules.FeeStructure.Commands;

namespace Application.Modules.FeeStructure.Handlers
{
    public class DeleteFeeStructureHandler(IFeeStructure context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteFeeStructureCommand, bool>
    {
        private readonly IFeeStructure _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteFeeStructureCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("FeeStructure", request.Id.ToString()!);
            var existingForAudit = await _context.GetFeeStructureById(request.Id);
            var deleted = await _context.DeleteFeeStructure(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("FeeStructure", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("FeeStructure", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
