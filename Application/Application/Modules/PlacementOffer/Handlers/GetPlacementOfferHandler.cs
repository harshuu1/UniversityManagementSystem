using MediatR;
using Interfaces;
using Application.Modules.PlacementOffer.Queries;
using Entities.Models.Response;

namespace Application.Modules.PlacementOffer.Handlers
{
    public class GetPlacementOfferHandler(IPlacementOffer context) : IRequestHandler<GetPlacementOfferQuery, Response>
    {
        private readonly IPlacementOffer _context = context;

        public async Task<Response> Handle(GetPlacementOfferQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetPlacementOffer(request.Request);
            return result;
        }
    }
}
