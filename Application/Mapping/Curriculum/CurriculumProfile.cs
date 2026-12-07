using Application.AuditResolver;
using AutoMapper;
using Entities.Models.Curriculum;

namespace Mappings.Curriculum
{
    public class CurriculumProfile : Profile
    {
        public CurriculumProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.Curriculum.CardView.CurriculumCardViewProfileDTO, CurriculumModel>()
                .AfterMap<AuditResolver<DTOs.Curriculum.CardView.CurriculumCardViewProfileDTO, CurriculumModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<CurriculumModel, DTOs.Curriculum.List.CurriculumListProfileDTO>();

            #endregion
        }
    }
}
