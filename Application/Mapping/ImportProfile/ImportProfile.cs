
using Application.AuditResolver;
using AutoMapper;
using DTOs.ImportProfile;
using Entities.Models.ImportProfile;

namespace Mappings.ImportProfile
{
    public class ImportProfile : Profile
    {
        public ImportProfile()
        {
            CreateMap<ImportProfileDTO, ImportProfileModel>().
                AfterMap<AuditResolver<ImportProfileDTO, ImportProfileModel>>();
            CreateMap<ImporterDTO, ImporterModel>().
                AfterMap<AuditResolver<ImporterDTO, ImporterModel>>();
            CreateMap<ImportProfileFieldDTO, ImportProfileFieldModel>().
           AfterMap<AuditResolver<ImportProfileFieldDTO, ImportProfileFieldModel>>();
        }
    }
}
