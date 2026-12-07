using Entities.Models.StudentProfile;
using Entities.Models.Request;
using Entities.Models.Response;
using DTOs.StudentProfileFormDocument;

namespace Interfaces
{
    public interface IStudentProfileFormDocument
    {
        Task<int> Create(StudentProfileFormDocumentModel document);
        Task<bool> Update(StudentProfileFormDocumentModel document);
        Task<bool> Delete(int id);
        Task<StudentProfileFormDocumentDTO?> GetById(int id);
        Task<Response> GetAll(Request request, int id);
    }
}
