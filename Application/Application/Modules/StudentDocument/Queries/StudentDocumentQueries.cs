using DTOs.StudentDocument;
using Entities.Models.StudentDocument;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.StudentDocument.Queries
{
     public sealed record GetAllStudentDocumentsQuery() : IRequest<IEnumerable<StudentDocumentModel>>;
     public sealed record GetStudentDocumentByIdQuery(Int32 Id) : IRequest<StudentDocumentModel?>;
     public sealed record GetStudentDocumentQuery(Request Request) : IRequest<Response>;
     public sealed record GetStudentDocumentListProfileQuery(Request Request) : IRequest<Response>;
}
