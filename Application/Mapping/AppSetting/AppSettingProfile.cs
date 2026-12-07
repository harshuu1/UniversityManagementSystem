using Application.AuditResolver;
using AutoMapper;
using DTOs.AppSetting;
using Entities.Models.AppSetting;

namespace Mappings.AppSetting
{
    public class AppSettingProfile : Profile
    { 
        public AppSettingProfile() 
        {
            #region POST & PUT Dto Mapping
            //mapping of original model with create and update dto

            CreateMap<AppSettingDTO, AppSettingModel>()
             .AfterMap<AuditResolver<AppSettingDTO, AppSettingModel>>();

            #endregion


        }
    }
}
