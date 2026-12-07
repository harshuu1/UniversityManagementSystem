using Application.AuditResolver;
using AutoMapper;
using DTOs.ScopeFields;
using Entities.Models.ScopeFields;

namespace Mappings.ScopeFields
{
    public class ScopeFieldProfile : Profile
    {
        public ScopeFieldProfile()
        {
            CreateMap<ScopeFieldSaveDTO, ScopeFieldsModel>()
                .AfterMap<AuditResolver<ScopeFieldSaveDTO, ScopeFieldsModel>>();
        }
    }
}