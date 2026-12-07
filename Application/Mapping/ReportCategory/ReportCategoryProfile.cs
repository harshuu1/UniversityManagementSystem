using Application.AuditResolver;
using AutoMapper;
using DTOs.ReportCategory;
using Entities.Models.ReportCategory;

namespace Mappings.ReportCategory
{
    public class ReportCategoryProfile : Profile
    {
        public ReportCategoryProfile()
        {
            #region POST & PUT Dto Mapping
            CreateMap<ReportCategoryDto, ReportCategoryModel>()
                .AfterMap<AuditResolver<ReportCategoryDto, ReportCategoryModel>>();

            CreateMap<ParentCategoryDto, ReportCategoryDto>();
            #endregion
        }
    }
}
