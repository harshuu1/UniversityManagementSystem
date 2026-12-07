using MediatR;
using Interfaces;
using Application.Modules.IqacCriterion.Commands;

namespace Application.Modules.IqacCriterion.Handlers
{
    public class DeleteIqacCriterionHandler(IIqacCriterion context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteIqacCriterionCommand, bool>
    {
        private readonly IIqacCriterion _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteIqacCriterionCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("IqacCriterion", request.Id.ToString()!);
            var existingForAudit = await _context.GetIqacCriterionById(request.Id);
            var deleted = await _context.DeleteIqacCriterion(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("IqacCriterion", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("IqacCriterion", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
