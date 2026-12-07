using MediatR;
using Interfaces;
using Application.Modules.PaymentCollection.Queries;
using Entities.Models.Response;

namespace Application.Modules.PaymentCollection.Handlers
{
    public class GetPaymentCollectionHandler(IPaymentCollection context) : IRequestHandler<GetPaymentCollectionQuery, Response>
    {
        private readonly IPaymentCollection _context = context;

        public async Task<Response> Handle(GetPaymentCollectionQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetPaymentCollection(request.Request);
            return result;
        }
    }
}
