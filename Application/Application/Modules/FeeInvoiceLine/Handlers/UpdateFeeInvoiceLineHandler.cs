using MediatR;
using Interfaces;
using Application.Modules.FeeInvoiceLine.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.FeeInvoiceLine.Handlers
{
    public class UpdateFeeInvoiceLineHandler(IFeeInvoiceLine context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateFeeInvoiceLineCommand, CreationResponseModel<Int32>>
    {
        private readonly IFeeInvoiceLine _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateFeeInvoiceLineCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("FeeInvoiceLine", request.FeeInvoiceLine.ID.ToString()!);
            var existingForPerms = await _context.GetFeeInvoiceLineById(request.FeeInvoiceLine.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.FeeInvoiceLine, existingForPerms, "FeeInvoiceLine");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.FeeInvoiceLine, "LineTotal", "Quantity * UnitFee - DiscountAmount", null);
            var result = await _context.UpdateFeeInvoiceLine(request.FeeInvoiceLine);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("FeeInvoiceLine", request.FeeInvoiceLine.ID.ToString()!, existingForPerms, request.FeeInvoiceLine);
            }
            return result!;
        }
    }
}
