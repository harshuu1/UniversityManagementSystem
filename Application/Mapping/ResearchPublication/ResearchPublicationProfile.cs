using Application.AuditResolver;
using AutoMapper;
using Entities.Models.ResearchPublication;

namespace Mappings.ResearchPublication
{
    public class ResearchPublicationProfile : Profile
    {
        public ResearchPublicationProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.ResearchPublication.CardView.ResearchPublicationCardViewProfileDTO, ResearchPublicationModel>()
                .AfterMap<AuditResolver<DTOs.ResearchPublication.CardView.ResearchPublicationCardViewProfileDTO, ResearchPublicationModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<ResearchPublicationModel, DTOs.ResearchPublication.List.ResearchPublicationListProfileDTO>();

            #endregion
        }
    }
}
