using MediatR;
using Interfaces;
using Application.Modules.FeeInvoice.Queries;
using Entities.Models.Response;

namespace Application.Modules.FeeInvoice.Handlers
{
    public class GetFeeInvoiceListProfileHandler(IFeeInvoice context) : IRequestHandler<GetFeeInvoiceListProfileQuery, Response>
    {
        private readonly IFeeInvoice _context = context;

        public async Task<Response> Handle(GetFeeInvoiceListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetFeeInvoice_FeeInvoiceListProfile(request.Request);
            return result;
        }
    }
}
