using Application.AuditResolver;
using AutoMapper;
using Entities.Models.University;

namespace Mappings.University
{
    public class UniversityProfile : Profile
    {
        public UniversityProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.University.CardView.UniversityCardViewProfileDTO, UniversityModel>()
                .AfterMap<AuditResolver<DTOs.University.CardView.UniversityCardViewProfileDTO, UniversityModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<UniversityModel, DTOs.University.List.UniversityListProfileDTO>();

            #endregion
        }
    }
}
