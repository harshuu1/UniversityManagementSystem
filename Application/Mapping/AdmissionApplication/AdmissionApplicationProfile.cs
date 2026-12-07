using Application.AuditResolver;
using AutoMapper;
using Entities.Models.AdmissionApplication;

namespace Mappings.AdmissionApplication
{
    public class AdmissionApplicationProfile : Profile
    {
        public AdmissionApplicationProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.AdmissionApplication.CardView.AdmissionApplicationCardViewProfileDTO, AdmissionApplicationModel>()
                .AfterMap<AuditResolver<DTOs.AdmissionApplication.CardView.AdmissionApplicationCardViewProfileDTO, AdmissionApplicationModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<AdmissionApplicationModel, DTOs.AdmissionApplication.List.AdmissionApplicationListProfileDTO>();

            #endregion
        }
    }
}
