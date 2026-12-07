using MediatR;
using Interfaces;
using DTOs.FeeInvoice;
using Application.Modules.FeeInvoice.Queries;
using Entities.Models.FeeInvoice;

namespace Application.Modules.FeeInvoice.Handlers
{
    public class GetFeeInvoiceByIdHandler(IFeeInvoice context, IFieldPermission fieldPermission) : IRequestHandler<GetFeeInvoiceByIdQuery, FeeInvoiceModel?>
    {
        private readonly IFeeInvoice _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<FeeInvoiceModel?> Handle(GetFeeInvoiceByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetFeeInvoiceById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "FeeInvoice");
            return item;
        }
    }
}
