using Application.AuditResolver;
using AutoMapper;
using DTOs.Report;
using Entities.Models.Report;

namespace Mappings.Report
{
    public class ReportProfile : Profile
    {
        public ReportProfile()
        {
            #region POST & PUT Dto Mapping
            CreateMap<ReportDto, ReportModel>()
                .AfterMap<AuditResolver<ReportDto, ReportModel>>();

            CreateMap<ReportsByTypeQueryDto, ReportDto>();
            #endregion
        }
    }

}
