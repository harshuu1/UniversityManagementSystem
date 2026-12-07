using MediatR;
using Interfaces;
using DTOs.PlacementOffer;
using Application.Modules.PlacementOffer.Queries;
using Entities.Models.PlacementOffer;

namespace Application.Modules.PlacementOffer.Handlers
{
    public class GetPlacementOfferByIdHandler(IPlacementOffer context, IFieldPermission fieldPermission) : IRequestHandler<GetPlacementOfferByIdQuery, PlacementOfferModel?>
    {
        private readonly IPlacementOffer _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<PlacementOfferModel?> Handle(GetPlacementOfferByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetPlacementOfferById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "PlacementOffer");
            return item;
        }
    }
}
