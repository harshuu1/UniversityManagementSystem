using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.StudentDocument;
using DTOs.StudentDocument;

namespace Interfaces
    {
    public interface IStudentDocument
    {
        Task<Response>GetStudentDocument(Request request);
        Task<List<StudentDocumentModel>> GetAllStudentDocument();
        Task<StudentDocumentModel?> GetStudentDocumentById(Int32 id);
        Task<Response> GetStudentDocument_StudentDocumentListProfile(Request request);
        Task<IEnumerable<StudentDocumentReferenceResponse>> GetStudentDocumentReferencesAsync(Int32 studentdocumentId);
        Task<CreationResponseModel<Int32>>CreateStudentDocument(StudentDocumentModel studentdocument);
        Task<CreationResponseModel<Int32>>UpdateStudentDocument(StudentDocumentModel studentdocument);
        Task<bool>DeleteStudentDocument(Int32 id);
        Task<CreationResponseModel<Int32>>CreateStudentDocumentForm(StudentDocumentModel studentdocument);
        Task<CreationResponseModel<Int32>>UpdateStudentDocumentForm(StudentDocumentModel studentdocument);
    }
}
