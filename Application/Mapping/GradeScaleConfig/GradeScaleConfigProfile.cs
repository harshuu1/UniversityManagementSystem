using Application.AuditResolver;
using AutoMapper;
using Entities.Models.GradeScaleConfig;

namespace Mappings.GradeScaleConfig
{
    public class GradeScaleConfigProfile : Profile
    {
        public GradeScaleConfigProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.GradeScaleConfig.CardView.GradeScaleConfigCardViewProfileDTO, GradeScaleConfigModel>()
                .AfterMap<AuditResolver<DTOs.GradeScaleConfig.CardView.GradeScaleConfigCardViewProfileDTO, GradeScaleConfigModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<GradeScaleConfigModel, DTOs.GradeScaleConfig.List.GradeScaleConfigListProfileDTO>();

            #endregion
        }
    }
}
