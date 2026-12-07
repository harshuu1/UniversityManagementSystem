using Application.AuditResolver;
using AutoMapper;
using Entities.Models.LmsCourseContent;

namespace Mappings.LmsCourseContent
{
    public class LmsCourseContentProfile : Profile
    {
        public LmsCourseContentProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.LmsCourseContent.CardView.LmsCourseContentCardViewProfileDTO, LmsCourseContentModel>()
                .AfterMap<AuditResolver<DTOs.LmsCourseContent.CardView.LmsCourseContentCardViewProfileDTO, LmsCourseContentModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<LmsCourseContentModel, DTOs.LmsCourseContent.List.LmsCourseContentListProfileDTO>();

            #endregion
        }
    }
}
