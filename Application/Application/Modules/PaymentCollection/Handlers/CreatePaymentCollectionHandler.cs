using MediatR;
using Interfaces;
using Application.Modules.PaymentCollection.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.PaymentCollection.Handlers
{
    public class CreatePaymentCollectionHandler(IPaymentCollection context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreatePaymentCollectionCommand, CreationResponseModel<Int32>>
    {
        private readonly IPaymentCollection _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreatePaymentCollectionCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.PaymentCollection, "PaymentCollection");
            var result = await _context.CreatePaymentCollection(request.PaymentCollection);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "PaymentCollection", result.Id.ToString()!, request.PaymentCollection.CREATEDBY);
                await _auditLog.LogCreateAsync("PaymentCollection", result.Id.ToString()!, request.PaymentCollection);
            }
            return result!;
        }
    }
}
