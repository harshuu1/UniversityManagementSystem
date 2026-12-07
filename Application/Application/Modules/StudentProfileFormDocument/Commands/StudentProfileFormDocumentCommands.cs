using MediatR;
using Microsoft.AspNetCore.Mvc;
using DTOs.StudentProfileFormDocument;

namespace Application.Modules.StudentProfileFormDocument.Commands
{
    public static class StudentProfileFormDocumentCommands
    {
        // Create Document
        public sealed record CreateDocumentCommand(StudentProfileFormDocumentDTO Document) : IRequest<int>;

        // Update Document
        public sealed record UpdateDocumentCommand(StudentProfileFormDocumentDTO Document) : IRequest<bool>;

        // Delete Document
        public sealed record DeleteDocumentCommand(int Id) : IRequest<bool>;
    }
}
