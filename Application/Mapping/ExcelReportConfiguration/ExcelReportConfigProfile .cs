using AutoMapper;
using Application.AuditResolver;
using ClientAdmin.Models.ExcelReportConfiguration;
using DTOs; // make sure ExcelReportConfigDto is under this namespace

namespace Mappings.ExcelReportConfiguration
{
    public class ExcelReportConfigProfile : Profile
    {
        public ExcelReportConfigProfile()
        {
            CreateMap<ExcelReportConfigDto, ExcelReportConfigModel>()
                .AfterMap<AuditResolver<ExcelReportConfigDto, ExcelReportConfigModel>>();

            CreateMap<ExcelReportConfigModel, ExcelReportConfigDto>();
        }
    }
}
