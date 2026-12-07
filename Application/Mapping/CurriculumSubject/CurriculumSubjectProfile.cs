using Application.AuditResolver;
using AutoMapper;
using Entities.Models.CurriculumSubject;

namespace Mappings.CurriculumSubject
{
    public class CurriculumSubjectProfile : Profile
    {
        public CurriculumSubjectProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.CurriculumSubject.CardView.CurriculumSubjectCardViewProfileDTO, CurriculumSubjectModel>()
                .AfterMap<AuditResolver<DTOs.CurriculumSubject.CardView.CurriculumSubjectCardViewProfileDTO, CurriculumSubjectModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<CurriculumSubjectModel, DTOs.CurriculumSubject.List.CurriculumSubjectListProfileDTO>();

            #endregion
        }
    }
}
