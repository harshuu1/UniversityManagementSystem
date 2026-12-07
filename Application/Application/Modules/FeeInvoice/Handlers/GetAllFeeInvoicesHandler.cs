using MediatR;
using Interfaces;
using Entities.Models.FeeInvoice;
using Application.Modules.FeeInvoice.Queries;

namespace Application.Modules.FeeInvoice.Handlers
{
    public class GetAllFeeInvoicesHandler(IFeeInvoice context, IFieldPermission fieldPermission) : IRequestHandler<GetAllFeeInvoicesQuery, IEnumerable<FeeInvoiceModel>>
    {
        private readonly IFeeInvoice _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<FeeInvoiceModel>> Handle(GetAllFeeInvoicesQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllFeeInvoice()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "FeeInvoice");
            return items;
        }
    }
}
