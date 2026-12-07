using DTOs.Document;
using Entities.Models.Document;
using Entities.Models.Request;
using Entities.Models.Response;

namespace Interfaces
{
    public interface IDocument
    {
        Task<int> Create(DocumentModel document);
        Task<bool> Update(DocumentModel document);
        Task<bool> Delete(int id);
        Task<DocumentDto?> GetById(int id);
        Task<Response> GetPagedListAsync(Request request);
        Task<bool> IsDocumentExistsAsync(string name, int id);

    }
}
