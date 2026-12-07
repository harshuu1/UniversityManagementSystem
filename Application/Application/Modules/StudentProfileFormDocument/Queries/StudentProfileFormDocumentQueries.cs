using Entities.Models.StudentProfile;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;
using DTOs.StudentProfileFormDocument;

namespace Application.Modules.StudentProfileFormDocument.Queries
{
    public class StudentProfileFormDocumentQueries
    {
        // Retrieves all documents based on the provided request and form identifier.
        public sealed record GetDocumentsQuery(Request Request, int id) : IRequest<Response>;

        // Retrieves a single document record by its unique identifier.
        public sealed record GetDocumentByIdQuery(int Id) : IRequest<StudentProfileFormDocumentDTO?>;
    }
}
