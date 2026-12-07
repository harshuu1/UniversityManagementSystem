using Application.AuditResolver;
using AutoMapper;
using DTOs.SSOConfiguration;
using Entities.Models.SSOConfiguration;

namespace Mappings.SSOConfiguration;

public class SSOConfigurationProfile : Profile
{
    public SSOConfigurationProfile()
    {
        #region POST & PUT Dto Mapping

        // mapping of original model with create and update dto
        CreateMap<SSOConfigurationDto, SSOConfigurationModel>()
            .AfterMap<AuditResolver<SSOConfigurationDto, SSOConfigurationModel>>();

        #endregion POST & PUT Dto Mapping
    }
}
