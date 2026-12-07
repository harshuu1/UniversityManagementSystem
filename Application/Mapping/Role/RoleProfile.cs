using Application.AuditResolver;
using AutoMapper;
using DTOs.Role;
using Entities.Models.Role;

namespace Mappings.Role
{
    public class RoleProfile : Profile
    {
        public RoleProfile() 
        {
            #region POST & PUT Dto Mapping
            //mapping of original model with create and update dto
            CreateMap<RoleDTO, RoleModel>()
                .AfterMap<AuditResolver<RoleDTO, RoleModel>>();

            #endregion
        }
    }
}
