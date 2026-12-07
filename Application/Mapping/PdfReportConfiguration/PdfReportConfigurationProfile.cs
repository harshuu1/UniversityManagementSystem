using Application.AuditResolver;
using AutoMapper;
using DTOs.PdfReportConfiguration;
using Entities.Models.PdfReportConfiguration;

namespace Mappings.PdfReportConfiguration
{
    public class PdfReportConfigurationProfile : Profile
    {
        public PdfReportConfigurationProfile()
        {
            #region POST & PUT Dto Mapping
            CreateMap<PRCDto, PdfReportConfigurationModel>()
                .AfterMap<AuditResolver<PRCDto, PdfReportConfigurationModel>>();
            #endregion

            #region Duplicate check Dto Mapping
            CreateMap<PRCDto, CheckDuplicatePRCDto>();
            #endregion
        }
    }
}
