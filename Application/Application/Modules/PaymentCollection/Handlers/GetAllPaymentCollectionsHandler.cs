using MediatR;
using Interfaces;
using Entities.Models.PaymentCollection;
using Application.Modules.PaymentCollection.Queries;

namespace Application.Modules.PaymentCollection.Handlers
{
    public class GetAllPaymentCollectionsHandler(IPaymentCollection context, IFieldPermission fieldPermission) : IRequestHandler<GetAllPaymentCollectionsQuery, IEnumerable<PaymentCollectionModel>>
    {
        private readonly IPaymentCollection _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<PaymentCollectionModel>> Handle(GetAllPaymentCollectionsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllPaymentCollection()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "PaymentCollection");
            return items;
        }
    }
}
