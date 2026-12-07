using Application.AuditResolver;
using AutoMapper;
using DTOs.MenuPermission;
using Entities.Models.MenuPermission;


namespace Mappings.MenuPermission
{
    public class MenuPermissionProfile : Profile
    {
        public MenuPermissionProfile() 
        {
            #region POST & PUT Dto Mapping
            //mapping of original model with create and update dto
            CreateMap<UpdateMenuPermissionDto, MenuPermissionModel>()
                .AfterMap<AuditResolver<UpdateMenuPermissionDto, MenuPermissionModel>>();

            #endregion
        }
    }
}
