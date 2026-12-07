using MediatR;
using Interfaces;
using Application.Modules.FeeInvoiceLine.Queries;
using Entities.Models.Response;

namespace Application.Modules.FeeInvoiceLine.Handlers
{
    public class GetFeeInvoiceLineHandler(IFeeInvoiceLine context) : IRequestHandler<GetFeeInvoiceLineQuery, Response>
    {
        private readonly IFeeInvoiceLine _context = context;

        public async Task<Response> Handle(GetFeeInvoiceLineQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetFeeInvoiceLine(request.Request);
            return result;
        }
    }
}
