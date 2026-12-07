using AutoMapper;
using Application.AuditResolver;
using DTOs.AdmissionApplicationFormDocument;
using Entities.Models.AdmissionApplication;

namespace Mappings.AdmissionApplicationFormDocument
{
    public class AdmissionApplicationFormDocumentProfile : Profile
    {
        public AdmissionApplicationFormDocumentProfile()
        {

             #region POST & PUT Dto Mapping
             CreateMap<AdmissionApplicationFormDocumentDTO, AdmissionApplicationFormDocumentModel>()
                .AfterMap<AuditResolver<AdmissionApplicationFormDocumentDTO, AdmissionApplicationFormDocumentModel>>();

             #endregion
        }
    }
}
