using MediatR;
using Interfaces;
using Entities.Models.PlacementOffer;
using Application.Modules.PlacementOffer.Queries;

namespace Application.Modules.PlacementOffer.Handlers
{
    public class GetAllPlacementOffersHandler(IPlacementOffer context, IFieldPermission fieldPermission) : IRequestHandler<GetAllPlacementOffersQuery, IEnumerable<PlacementOfferModel>>
    {
        private readonly IPlacementOffer _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<PlacementOfferModel>> Handle(GetAllPlacementOffersQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllPlacementOffer()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "PlacementOffer");
            return items;
        }
    }
}
