using MediatR;
using Interfaces;
using Application.Modules.FeeInvoiceLine.Queries;
using Entities.Models.Response;

namespace Application.Modules.FeeInvoiceLine.Handlers
{
    public class GetFeeInvoiceLineListProfileHandler(IFeeInvoiceLine context) : IRequestHandler<GetFeeInvoiceLineListProfileQuery, Response>
    {
        private readonly IFeeInvoiceLine _context = context;

        public async Task<Response> Handle(GetFeeInvoiceLineListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetFeeInvoiceLine_FeeInvoiceLineListProfile(request.Request);
            return result;
        }
    }
}
