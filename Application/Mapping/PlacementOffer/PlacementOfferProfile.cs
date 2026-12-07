using Application.AuditResolver;
using AutoMapper;
using Entities.Models.PlacementOffer;

namespace Mappings.PlacementOffer
{
    public class PlacementOfferProfile : Profile
    {
        public PlacementOfferProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.PlacementOffer.CardView.PlacementOfferCardViewProfileDTO, PlacementOfferModel>()
                .AfterMap<AuditResolver<DTOs.PlacementOffer.CardView.PlacementOfferCardViewProfileDTO, PlacementOfferModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<PlacementOfferModel, DTOs.PlacementOffer.List.PlacementOfferListProfileDTO>();

            #endregion
        }
    }
}
