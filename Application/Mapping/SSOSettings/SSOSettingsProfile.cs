using Application.AuditResolver;
using AutoMapper;
using DTOs.SSOSettings;
using Entities.Models.SSOSettings;


namespace Mappings.SSOSettings
{
    public class SSOSettingsProfile : Profile
    {
        public SSOSettingsProfile()
        {
            #region POST & PUT Dto Mapping

            CreateMap<SSOSettingsDto, SSOSettingsModel>()
           .AfterMap<AuditResolver<SSOSettingsDto, SSOSettingsModel>>();


            #endregion
        }
    }
}
