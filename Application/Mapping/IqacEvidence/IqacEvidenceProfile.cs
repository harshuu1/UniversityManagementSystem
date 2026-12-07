using Application.AuditResolver;
using AutoMapper;
using Entities.Models.IqacEvidence;

namespace Mappings.IqacEvidence
{
    public class IqacEvidenceProfile : Profile
    {
        public IqacEvidenceProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.IqacEvidence.CardView.IqacEvidenceCardViewProfileDTO, IqacEvidenceModel>()
                .AfterMap<AuditResolver<DTOs.IqacEvidence.CardView.IqacEvidenceCardViewProfileDTO, IqacEvidenceModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<IqacEvidenceModel, DTOs.IqacEvidence.List.IqacEvidenceListProfileDTO>();

            #endregion
        }
    }
}
