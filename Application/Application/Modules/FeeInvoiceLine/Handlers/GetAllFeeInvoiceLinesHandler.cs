using MediatR;
using Interfaces;
using Entities.Models.FeeInvoiceLine;
using Application.Modules.FeeInvoiceLine.Queries;

namespace Application.Modules.FeeInvoiceLine.Handlers
{
    public class GetAllFeeInvoiceLinesHandler(IFeeInvoiceLine context, IFieldPermission fieldPermission) : IRequestHandler<GetAllFeeInvoiceLinesQuery, IEnumerable<FeeInvoiceLineModel>>
    {
        private readonly IFeeInvoiceLine _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<FeeInvoiceLineModel>> Handle(GetAllFeeInvoiceLinesQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllFeeInvoiceLine()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "FeeInvoiceLine");
            return items;
        }
    }
}
