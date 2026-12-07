using Application.AuditResolver;
using AutoMapper;
using Entities.Models.UniversityEvent;

namespace Mappings.UniversityEvent
{
    public class UniversityEventProfile : Profile
    {
        public UniversityEventProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.UniversityEvent.CardView.UniversityEventCardViewProfileDTO, UniversityEventModel>()
                .AfterMap<AuditResolver<DTOs.UniversityEvent.CardView.UniversityEventCardViewProfileDTO, UniversityEventModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<UniversityEventModel, DTOs.UniversityEvent.List.UniversityEventListProfileDTO>();

            #endregion
        }
    }
}
