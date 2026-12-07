using Entities.Models.AdmissionApplication;
using Entities.Models.Request;
using Entities.Models.Response;
using DTOs.AdmissionApplicationFormDocument;

namespace Interfaces
{
    public interface IAdmissionApplicationFormDocument
    {
        Task<int> Create(AdmissionApplicationFormDocumentModel document);
        Task<bool> Update(AdmissionApplicationFormDocumentModel document);
        Task<bool> Delete(int id);
        Task<AdmissionApplicationFormDocumentDTO?> GetById(int id);
        Task<Response> GetAll(Request request, int id);
    }
}
