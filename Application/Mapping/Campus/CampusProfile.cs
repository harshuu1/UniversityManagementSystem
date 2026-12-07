using Application.AuditResolver;
using AutoMapper;
using Entities.Models.Campus;

namespace Mappings.Campus
{
    public class CampusProfile : Profile
    {
        public CampusProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.Campus.CardView.CampusCardViewProfileDTO, CampusModel>()
                .AfterMap<AuditResolver<DTOs.Campus.CardView.CampusCardViewProfileDTO, CampusModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<CampusModel, DTOs.Campus.List.CampusListProfileDTO>();

            #endregion
        }
    }
}
