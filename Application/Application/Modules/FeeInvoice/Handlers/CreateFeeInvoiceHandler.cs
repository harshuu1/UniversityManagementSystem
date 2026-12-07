using MediatR;
using Interfaces;
using Application.Modules.FeeInvoice.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.FeeInvoice.Handlers
{
    public class CreateFeeInvoiceHandler(IFeeInvoice context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateFeeInvoiceCommand, CreationResponseModel<Int32>>
    {
        private readonly IFeeInvoice _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateFeeInvoiceCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.FeeInvoice, "FeeInvoice");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.FeeInvoice, "NetPayableAmount", "TuitionFee + ExamFee + HostelFee + TransportFee + LateFee - ScholarshipDiscount", null);
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.FeeInvoice, "BalanceDue", "NetPayableAmount - AmountPaid", null);
            var result = await _context.CreateFeeInvoice(request.FeeInvoice);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "FeeInvoice", result.Id.ToString()!, request.FeeInvoice.CREATEDBY);
                await _auditLog.LogCreateAsync("FeeInvoice", result.Id.ToString()!, request.FeeInvoice);
            }
            return result!;
        }
    }
}
