using MediatR;
using Interfaces;
using Application.Modules.FeeInvoice.Queries;
using Entities.Models.Response;

namespace Application.Modules.FeeInvoice.Handlers
{
    public class GetFeeInvoiceHandler(IFeeInvoice context) : IRequestHandler<GetFeeInvoiceQuery, Response>
    {
        private readonly IFeeInvoice _context = context;

        public async Task<Response> Handle(GetFeeInvoiceQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetFeeInvoice(request.Request);
            return result;
        }
    }
}
