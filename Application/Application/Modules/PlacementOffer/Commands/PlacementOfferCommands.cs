using Entities.Models.PlacementOffer;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.PlacementOffer.CardView;

namespace Application.Modules.PlacementOffer.Commands
{
     public sealed record CreatePlacementOfferCommand(PlacementOfferModel PlacementOffer) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdatePlacementOfferCommand(PlacementOfferModel PlacementOffer) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeletePlacementOfferCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreatePlacementOfferFormCommand(PlacementOfferCardViewProfileDTO placementoffer) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdatePlacementOfferFormCommand(PlacementOfferCardViewProfileDTO placementoffer) : IRequest<CreationResponseModel<Int32>>;
}
