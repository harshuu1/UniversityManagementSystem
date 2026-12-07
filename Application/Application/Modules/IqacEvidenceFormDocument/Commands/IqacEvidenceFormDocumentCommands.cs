using MediatR;
using Microsoft.AspNetCore.Mvc;
using DTOs.IqacEvidenceFormDocument;

namespace Application.Modules.IqacEvidenceFormDocument.Commands
{
    public static class IqacEvidenceFormDocumentCommands
    {
        // Create Document
        public sealed record CreateDocumentCommand(IqacEvidenceFormDocumentDTO Document) : IRequest<int>;

        // Update Document
        public sealed record UpdateDocumentCommand(IqacEvidenceFormDocumentDTO Document) : IRequest<bool>;

        // Delete Document
        public sealed record DeleteDocumentCommand(int Id) : IRequest<bool>;
    }
}
