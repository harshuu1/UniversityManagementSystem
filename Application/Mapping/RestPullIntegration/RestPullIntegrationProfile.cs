using Application.AuditResolver;
using AutoMapper;
using DTOs.RestPullIntegration;
using Entities.Models.RestPullIntegration;

namespace Mappings.RestPullIntegration
{
    public class RestPullIntegrationProfile : Profile
    {
        public RestPullIntegrationProfile()
        {

            #region POST & PUT Dto Mapping For Header
            //mapping of original model with create and update dto
            CreateMap<RestPullIntegrationHeaderDto, RestPullIntegrationHeaderModel>()
             .AfterMap<AuditResolver<RestPullIntegrationHeaderDto, RestPullIntegrationHeaderModel>>();
            #endregion
            #region POST & PUT Dto Mapping For Deatil
            //mapping of original model with create and update dto
            CreateMap<RestPullIntegrationDetailDto, RestPullIntegrationDetailModel>()
             .AfterMap<AuditResolver<RestPullIntegrationDetailDto, RestPullIntegrationDetailModel>>();
            #endregion
            #region POST & PUT Dto Mapping RequestParameter
            CreateMap<RequestParameterDto, RequestParameter>()
             .AfterMap<AuditResolver<RequestParameterDto, RequestParameter>>();
            #endregion
            #region GET Dto Mapping RestResponseField
            CreateMap<RestPullIntegrationDetailModel, RestResponseFieldDto>();
            #endregion
        }
    }
}
