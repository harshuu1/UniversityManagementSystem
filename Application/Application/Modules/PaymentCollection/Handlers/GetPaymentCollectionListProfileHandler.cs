using MediatR;
using Interfaces;
using Application.Modules.PaymentCollection.Queries;
using Entities.Models.Response;

namespace Application.Modules.PaymentCollection.Handlers
{
    public class GetPaymentCollectionListProfileHandler(IPaymentCollection context) : IRequestHandler<GetPaymentCollectionListProfileQuery, Response>
    {
        private readonly IPaymentCollection _context = context;

        public async Task<Response> Handle(GetPaymentCollectionListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetPaymentCollection_PaymentCollectionListProfile(request.Request);
            return result;
        }
    }
}
