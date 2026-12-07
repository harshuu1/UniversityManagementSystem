using MediatR;
using Interfaces;
using Application.Modules.FeeInvoiceLine.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.FeeInvoiceLine.Handlers
{
    public class CreateFeeInvoiceLineHandler(IFeeInvoiceLine context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateFeeInvoiceLineCommand, CreationResponseModel<Int32>>
    {
        private readonly IFeeInvoiceLine _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateFeeInvoiceLineCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.FeeInvoiceLine, "FeeInvoiceLine");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.FeeInvoiceLine, "LineTotal", "Quantity * UnitFee - DiscountAmount", null);
            var result = await _context.CreateFeeInvoiceLine(request.FeeInvoiceLine);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "FeeInvoiceLine", result.Id.ToString()!, request.FeeInvoiceLine.CREATEDBY);
                await _auditLog.LogCreateAsync("FeeInvoiceLine", result.Id.ToString()!, request.FeeInvoiceLine);
            }
            return result!;
        }
    }
}
