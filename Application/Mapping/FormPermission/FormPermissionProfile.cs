using Application.AuditResolver;
using AutoMapper;
using DTOs.FormPermission;
using Entities.Models.FormPermission;
namespace Mappings.FormPermission { public class FormPermissionProfile : Profile
    {
        public FormPermissionProfile()
        {
            // DTO  Entity mapping
            CreateMap<FormPermissionDto, FormPermissionModel>()
                  .AfterMap<AuditResolver<FormPermissionDto, FormPermissionModel>>();
        }
    }
}