using Entities.Models.IqacEvidence;
using Entities.Models.Request;
using Entities.Models.Response;
using DTOs.IqacEvidenceFormDocument;

namespace Interfaces
{
    public interface IIqacEvidenceFormDocument
    {
        Task<int> Create(IqacEvidenceFormDocumentModel document);
        Task<bool> Update(IqacEvidenceFormDocumentModel document);
        Task<bool> Delete(int id);
        Task<IqacEvidenceFormDocumentDTO?> GetById(int id);
        Task<Response> GetAll(Request request, int id);
    }
}
