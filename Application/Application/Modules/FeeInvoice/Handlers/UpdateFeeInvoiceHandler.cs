using MediatR;
using Interfaces;
using Application.Modules.FeeInvoice.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.FeeInvoice.Handlers
{
    public class UpdateFeeInvoiceHandler(IFeeInvoice context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateFeeInvoiceCommand, CreationResponseModel<Int32>>
    {
        private readonly IFeeInvoice _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateFeeInvoiceCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("FeeInvoice", request.FeeInvoice.ID.ToString()!);
            var existingForPerms = await _context.GetFeeInvoiceById(request.FeeInvoice.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.FeeInvoice, existingForPerms, "FeeInvoice");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.FeeInvoice, "NetPayableAmount", "TuitionFee + ExamFee + HostelFee + TransportFee + LateFee - ScholarshipDiscount", null);
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.FeeInvoice, "BalanceDue", "NetPayableAmount - AmountPaid", null);
            var result = await _context.UpdateFeeInvoice(request.FeeInvoice);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("FeeInvoice", request.FeeInvoice.ID.ToString()!, existingForPerms, request.FeeInvoice);
            }
            return result!;
        }
    }
}
