using Application.AuditResolver;
using AutoMapper;
using Entities.Models.Designation;

namespace Mappings.Designation
{
    public class DesignationProfile : Profile
    {
        public DesignationProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.Designation.CardView.DesignationCardViewProfileDTO, DesignationModel>()
                .AfterMap<AuditResolver<DTOs.Designation.CardView.DesignationCardViewProfileDTO, DesignationModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<DesignationModel, DTOs.Designation.List.DesignationListProfileDTO>();

            #endregion
        }
    }
}
