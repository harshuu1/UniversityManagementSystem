using MediatR;
using Interfaces;
using Application.Modules.PaymentCollection.Commands;

namespace Application.Modules.PaymentCollection.Handlers
{
    public class DeletePaymentCollectionHandler(IPaymentCollection context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeletePaymentCollectionCommand, bool>
    {
        private readonly IPaymentCollection _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeletePaymentCollectionCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("PaymentCollection", request.Id.ToString()!);
            var existingForAudit = await _context.GetPaymentCollectionById(request.Id);
            var deleted = await _context.DeletePaymentCollection(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("PaymentCollection", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("PaymentCollection", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
