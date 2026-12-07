using Application.AuditResolver;
using AutoMapper;
using Entities.Models.AlumniProfile;

namespace Mappings.AlumniProfile
{
    public class AlumniProfileProfile : Profile
    {
        public AlumniProfileProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.AlumniProfile.CardView.AlumniProfileCardViewProfileDTO, AlumniProfileModel>()
                .AfterMap<AuditResolver<DTOs.AlumniProfile.CardView.AlumniProfileCardViewProfileDTO, AlumniProfileModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<AlumniProfileModel, DTOs.AlumniProfile.List.AlumniProfileListProfileDTO>();

            #endregion
        }
    }
}
