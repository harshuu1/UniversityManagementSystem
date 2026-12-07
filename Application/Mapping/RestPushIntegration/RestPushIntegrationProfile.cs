using Application.AuditResolver;
using AutoMapper;
using DTOs.RestPushIntegration;
using Entities.Models.RestPushIntegration;

namespace Mappings.RestPushIntegration
{
    public class RestPushIntegrationProfile : Profile
    {
        public RestPushIntegrationProfile()
        {
            #region POST & PUT Dto Mapping (For HeaderConfiguration)
            //mapping of original model with create and update dto
            CreateMap<RestPushIntegrationDTO, RestPushIntegrationFrameworkHeaderModel>()
                .AfterMap<AuditResolver<RestPushIntegrationDTO, RestPushIntegrationFrameworkHeaderModel>>();

            #endregion

            #region POST & PUT Dto Mapping (For DetailConfiguration)
            //mapping of original model with create and update dto
            CreateMap<RestPushIntegrationDetailDTO, RestPushIntegrationFrameworkDetailModel>()
                .AfterMap<AuditResolver<RestPushIntegrationDetailDTO, RestPushIntegrationFrameworkDetailModel>>();

            #endregion

            #region POST & PUT Dto Mapping (For RequestParameter)
            //mapping of original model with create and update dto
            CreateMap<RequestParameterDTO, RESTPushIntegrationRequestParametersModel>()
                .AfterMap<AuditResolver<RequestParameterDTO, RESTPushIntegrationRequestParametersModel>>();

            #endregion
        }
    }
}
