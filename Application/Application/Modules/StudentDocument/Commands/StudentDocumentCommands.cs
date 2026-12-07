using Entities.Models.StudentDocument;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.StudentDocument.CardView;

namespace Application.Modules.StudentDocument.Commands
{
     public sealed record CreateStudentDocumentCommand(StudentDocumentModel StudentDocument) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateStudentDocumentCommand(StudentDocumentModel StudentDocument) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteStudentDocumentCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateStudentDocumentFormCommand(StudentDocumentCardViewProfileDTO studentdocument) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateStudentDocumentFormCommand(StudentDocumentCardViewProfileDTO studentdocument) : IRequest<CreationResponseModel<Int32>>;
}
