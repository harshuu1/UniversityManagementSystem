using Application.AuditResolver;
using AutoMapper;
using DTOs.DynamicMenu;
using Entities.Models.Menu;
using Entities.Models.RedirectPermission;
using Entities.Models.ReportCategory;
using Entities.Models.RoleFormPermission;

namespace Mappings.DynamicMenu
{
    public class DynamicMenuProfile : Profile
    {
        public DynamicMenuProfile()
        {
            CreateMap<MenuDTO, MenuModel>();

            CreateMap<MenuItemDTO, MenuItemModel>();

            CreateMap<ReportCategoryDTO, ReportCategoryModel>()
             .AfterMap<AuditResolver<ReportCategoryDTO, ReportCategoryModel>>();

            CreateMap<RoleFormPermissionDTO, RoleFormPermissionModel>();

            CreateMap<RedirectPermissionDTO, RedirectPermissionModel>();
        }
    }

}
