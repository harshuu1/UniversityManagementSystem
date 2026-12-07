using MediatR;
using Interfaces;
using DTOs.PaymentCollection;
using Application.Modules.PaymentCollection.Queries;
using Entities.Models.PaymentCollection;

namespace Application.Modules.PaymentCollection.Handlers
{
    public class GetPaymentCollectionByIdHandler(IPaymentCollection context, IFieldPermission fieldPermission) : IRequestHandler<GetPaymentCollectionByIdQuery, PaymentCollectionModel?>
    {
        private readonly IPaymentCollection _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<PaymentCollectionModel?> Handle(GetPaymentCollectionByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetPaymentCollectionById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "PaymentCollection");
            return item;
        }
    }
}
