using Application.AuditResolver;
using AutoMapper;
using DTOs.Integration;
using Entities.Models.Integration;

namespace Mappings.Integration
{
    public class IntegrationProfile : Profile
    {
        public IntegrationProfile()
        {
            //mapping of original model with create and update dto
            CreateMap<IntegrationDTO, IntegrationModel>()
                        .AfterMap<AuditResolver<IntegrationDTO, IntegrationModel>>();


            // ChildOne Mapping
            CreateMap<ChaildOneIntegartionFieldDTO, ChaildOneIntegartionField>();

            // ChildTwo Mapping
            CreateMap<ChaildTwoIntegartionFieldDTO, ChaildTwoIntegartionField>();
        }
    }
}
