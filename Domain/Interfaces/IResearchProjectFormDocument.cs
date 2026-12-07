using Entities.Models.ResearchProject;
using Entities.Models.Request;
using Entities.Models.Response;
using DTOs.ResearchProjectFormDocument;

namespace Interfaces
{
    public interface IResearchProjectFormDocument
    {
        Task<int> Create(ResearchProjectFormDocumentModel document);
        Task<bool> Update(ResearchProjectFormDocumentModel document);
        Task<bool> Delete(int id);
        Task<ResearchProjectFormDocumentDTO?> GetById(int id);
        Task<Response> GetAll(Request request, int id);
    }
}
