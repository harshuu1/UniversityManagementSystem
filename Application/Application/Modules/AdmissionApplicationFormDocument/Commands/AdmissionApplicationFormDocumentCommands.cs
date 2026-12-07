using MediatR;
using Microsoft.AspNetCore.Mvc;
using DTOs.AdmissionApplicationFormDocument;

namespace Application.Modules.AdmissionApplicationFormDocument.Commands
{
    public static class AdmissionApplicationFormDocumentCommands
    {
        // Create Document
        public sealed record CreateDocumentCommand(AdmissionApplicationFormDocumentDTO Document) : IRequest<int>;

        // Update Document
        public sealed record UpdateDocumentCommand(AdmissionApplicationFormDocumentDTO Document) : IRequest<bool>;

        // Delete Document
        public sealed record DeleteDocumentCommand(int Id) : IRequest<bool>;
    }
}
