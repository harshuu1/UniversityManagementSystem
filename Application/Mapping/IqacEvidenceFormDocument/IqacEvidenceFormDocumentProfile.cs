using AutoMapper;
using Application.AuditResolver;
using DTOs.IqacEvidenceFormDocument;
using Entities.Models.IqacEvidence;

namespace Mappings.IqacEvidenceFormDocument
{
    public class IqacEvidenceFormDocumentProfile : Profile
    {
        public IqacEvidenceFormDocumentProfile()
        {

             #region POST & PUT Dto Mapping
             CreateMap<IqacEvidenceFormDocumentDTO, IqacEvidenceFormDocumentModel>()
                .AfterMap<AuditResolver<IqacEvidenceFormDocumentDTO, IqacEvidenceFormDocumentModel>>();

             #endregion
        }
    }
}
