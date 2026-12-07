using Application.AuditResolver;
using AutoMapper;
using DTOs.ResourceString;
using Entities.Models.ResourceString;

namespace Mappings.ResourceString
{
    public class ResourceStringProfile : Profile
    {
        public ResourceStringProfile() 
        {
            #region POST & PUT Dto Mapping
            //mapping of original model with create and update dto
            CreateMap<ResourceStringDto, ResourceStringModel>()
                .AfterMap<AuditResolver<ResourceStringDto, ResourceStringModel>>();

            #endregion
        }
    }
}
