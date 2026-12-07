using MediatR;
using Interfaces;
using Application.Modules.PlacementOffer.Queries;
using Entities.Models.Response;

namespace Application.Modules.PlacementOffer.Handlers
{
    public class GetPlacementOfferListProfileHandler(IPlacementOffer context) : IRequestHandler<GetPlacementOfferListProfileQuery, Response>
    {
        private readonly IPlacementOffer _context = context;

        public async Task<Response> Handle(GetPlacementOfferListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetPlacementOffer_PlacementOfferListProfile(request.Request);
            return result;
        }
    }
}
