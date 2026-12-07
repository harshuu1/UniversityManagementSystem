using MediatR;
using Interfaces;
using Application.Modules.PaymentCollection.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.PaymentCollection.Handlers
{
    public class UpdatePaymentCollectionHandler(IPaymentCollection context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdatePaymentCollectionCommand, CreationResponseModel<Int32>>
    {
        private readonly IPaymentCollection _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdatePaymentCollectionCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("PaymentCollection", request.PaymentCollection.ID.ToString()!);
            var existingForPerms = await _context.GetPaymentCollectionById(request.PaymentCollection.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.PaymentCollection, existingForPerms, "PaymentCollection");
            var result = await _context.UpdatePaymentCollection(request.PaymentCollection);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("PaymentCollection", request.PaymentCollection.ID.ToString()!, existingForPerms, request.PaymentCollection);
            }
            return result!;
        }
    }
}
