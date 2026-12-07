using MediatR;
using Interfaces;
using DTOs.FeeInvoiceLine;
using Application.Modules.FeeInvoiceLine.Queries;
using Entities.Models.FeeInvoiceLine;

namespace Application.Modules.FeeInvoiceLine.Handlers
{
    public class GetFeeInvoiceLineByIdHandler(IFeeInvoiceLine context, IFieldPermission fieldPermission) : IRequestHandler<GetFeeInvoiceLineByIdQuery, FeeInvoiceLineModel?>
    {
        private readonly IFeeInvoiceLine _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<FeeInvoiceLineModel?> Handle(GetFeeInvoiceLineByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetFeeInvoiceLineById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "FeeInvoiceLine");
            return item;
        }
    }
}
