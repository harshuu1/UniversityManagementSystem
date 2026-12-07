using Application.AuditResolver;
using AutoMapper;
using Entities.Models.AdmissionSession;

namespace Mappings.AdmissionSession
{
    public class AdmissionSessionProfile : Profile
    {
        public AdmissionSessionProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.AdmissionSession.CardView.AdmissionSessionCardViewProfileDTO, AdmissionSessionModel>()
                .AfterMap<AuditResolver<DTOs.AdmissionSession.CardView.AdmissionSessionCardViewProfileDTO, AdmissionSessionModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<AdmissionSessionModel, DTOs.AdmissionSession.List.AdmissionSessionListProfileDTO>();

            #endregion
        }
    }
}
