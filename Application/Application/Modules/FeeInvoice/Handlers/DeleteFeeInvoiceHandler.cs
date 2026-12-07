using MediatR;
using Interfaces;
using Application.Modules.FeeInvoice.Commands;

namespace Application.Modules.FeeInvoice.Handlers
{
    public class DeleteFeeInvoiceHandler(IFeeInvoice context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteFeeInvoiceCommand, bool>
    {
        private readonly IFeeInvoice _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteFeeInvoiceCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("FeeInvoice", request.Id.ToString()!);
            var existingForAudit = await _context.GetFeeInvoiceById(request.Id);
            var deleted = await _context.DeleteFeeInvoice(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("FeeInvoice", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("FeeInvoice", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
