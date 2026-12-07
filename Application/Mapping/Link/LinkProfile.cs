using Application.AuditResolver;
using AutoMapper;
using DTOs.Link;
using Entities.Models.Link;

namespace Mappings.Link
{
    public class LinkProfile : Profile
    {
        public LinkProfile()
        {
            #region POST & PUT Dto Mapping
            //mapping of original model with create and update dto
            CreateMap<LinkDto, LinkModel>()
                .AfterMap<AuditResolver<LinkDto, LinkModel>>();

            #endregion
      
        }
    }
}
