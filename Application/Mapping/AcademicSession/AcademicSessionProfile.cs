using Application.AuditResolver;
using AutoMapper;
using Entities.Models.AcademicSession;

namespace Mappings.AcademicSession
{
    public class AcademicSessionProfile : Profile
    {
        public AcademicSessionProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.AcademicSession.CardView.AcademicSessionCardViewProfileDTO, AcademicSessionModel>()
                .AfterMap<AuditResolver<DTOs.AcademicSession.CardView.AcademicSessionCardViewProfileDTO, AcademicSessionModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<AcademicSessionModel, DTOs.AcademicSession.List.AcademicSessionListProfileDTO>();

            #endregion
        }
    }
}
