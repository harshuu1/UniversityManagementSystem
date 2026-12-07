using Application.AuditResolver;
using AutoMapper;
using Entities.Models.AcademicSubject;

namespace Mappings.AcademicSubject
{
    public class AcademicSubjectProfile : Profile
    {
        public AcademicSubjectProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.AcademicSubject.CardView.AcademicSubjectCardViewProfileDTO, AcademicSubjectModel>()
                .AfterMap<AuditResolver<DTOs.AcademicSubject.CardView.AcademicSubjectCardViewProfileDTO, AcademicSubjectModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<AcademicSubjectModel, DTOs.AcademicSubject.List.AcademicSubjectListProfileDTO>();

            #endregion
        }
    }
}
