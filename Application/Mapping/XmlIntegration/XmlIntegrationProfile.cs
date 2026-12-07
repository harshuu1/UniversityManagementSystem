using Application.AuditResolver;
using AutoMapper;
using DTOs.XmlIntegration;
using XmlIntegrationEntity = Entities.Models.XmlIntegration.XmlIntegration;
using XmlIntegrationDetailEntity = Entities.Models.XmlIntegration.XmlIntegrationDetail;

namespace Mappings.XmlIntegration
{
    public class XmlIntegrationProfile : Profile
    {
        public XmlIntegrationProfile()
        {
            CreateMap<XmlIntegrationHeaderDTO, XmlIntegrationEntity>()
                .AfterMap<AuditResolver<XmlIntegrationHeaderDTO, XmlIntegrationEntity>>();

            CreateMap<XmlIntegrationDetailDTO, XmlIntegrationDetailEntity>()
                .AfterMap<AuditResolver<XmlIntegrationDetailDTO, XmlIntegrationDetailEntity>>();

            CreateMap<XmlIntegrationHeaderDTO, XmlIntegrationDto>();
            CreateMap<XmlIntegrationEntity, XmlIntegrationDto>().ReverseMap();
            CreateMap<XmlIntegrationDetailEntity, XmlIntegrationDetailDTO>().ReverseMap();
            
            CreateMap<XmlIntegrationDetailEntity, EntityDto>();
            CreateMap<XmlIntegrationDetailEntity, FieldDto>();
            CreateMap<XmlIntegrationDetailEntity, DetailTableDto>();
            CreateMap<XmlIntegrationDetailEntity, DetailEntityDto>();
        }
    }
}
