using Application.AuditResolver;
using AutoMapper;
using Entities.Models.TranscriptCertificate;

namespace Mappings.TranscriptCertificate
{
    public class TranscriptCertificateProfile : Profile
    {
        public TranscriptCertificateProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.TranscriptCertificate.CardView.TranscriptCertificateCardViewProfileDTO, TranscriptCertificateModel>()
                .AfterMap<AuditResolver<DTOs.TranscriptCertificate.CardView.TranscriptCertificateCardViewProfileDTO, TranscriptCertificateModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<TranscriptCertificateModel, DTOs.TranscriptCertificate.List.TranscriptCertificateListProfileDTO>();

            #endregion
        }
    }
}
