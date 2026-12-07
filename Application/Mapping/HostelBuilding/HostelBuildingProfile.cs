using Application.AuditResolver;
using AutoMapper;
using Entities.Models.HostelBuilding;

namespace Mappings.HostelBuilding
{
    public class HostelBuildingProfile : Profile
    {
        public HostelBuildingProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.HostelBuilding.CardView.HostelBuildingCardViewProfileDTO, HostelBuildingModel>()
                .AfterMap<AuditResolver<DTOs.HostelBuilding.CardView.HostelBuildingCardViewProfileDTO, HostelBuildingModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<HostelBuildingModel, DTOs.HostelBuilding.List.HostelBuildingListProfileDTO>();

            #endregion
        }
    }
}
