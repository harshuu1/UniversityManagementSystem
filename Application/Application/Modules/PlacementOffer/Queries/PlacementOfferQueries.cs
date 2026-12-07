using DTOs.PlacementOffer;
using Entities.Models.PlacementOffer;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.PlacementOffer.Queries
{
     public sealed record GetAllPlacementOffersQuery() : IRequest<IEnumerable<PlacementOfferModel>>;
     public sealed record GetPlacementOfferByIdQuery(Int32 Id) : IRequest<PlacementOfferModel?>;
     public sealed record GetPlacementOfferQuery(Request Request) : IRequest<Response>;
     public sealed record GetPlacementOfferListProfileQuery(Request Request) : IRequest<Response>;
}
