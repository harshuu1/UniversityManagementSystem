using AutoMapper;
using Application.AuditResolver;
using DTOs.FileIntegrations;
using Entities.Models.FileIntegration;

namespace Mappings.FileIntegrationMap;

public class FileIntegrationProfile : Profile
{
    public FileIntegrationProfile()
    {
        #region POST & PUT DTO Mapping

        CreateMap<CreateHeaderDTO, FileIntegrationHeaderModel>()
           .AfterMap<AuditResolver<CreateHeaderDTO, FileIntegrationHeaderModel>>();

        CreateMap<UpdateHeaderDTO, FileIntegrationHeaderModel>()
         .AfterMap<AuditResolver<UpdateHeaderDTO, FileIntegrationHeaderModel>>();

        CreateMap<CreateDetailDTO, FileIntegrationDetailModel>()
        .AfterMap<AuditResolver<CreateDetailDTO, FileIntegrationDetailModel>>();

        #endregion POST & PUT DTO Mapping
    }
}