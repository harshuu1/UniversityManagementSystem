using MediatR;
using Microsoft.AspNetCore.Mvc;
using DTOs.ResearchProjectFormDocument;

namespace Application.Modules.ResearchProjectFormDocument.Commands
{
    public static class ResearchProjectFormDocumentCommands
    {
        // Create Document
        public sealed record CreateDocumentCommand(ResearchProjectFormDocumentDTO Document) : IRequest<int>;

        // Update Document
        public sealed record UpdateDocumentCommand(ResearchProjectFormDocumentDTO Document) : IRequest<bool>;

        // Delete Document
        public sealed record DeleteDocumentCommand(int Id) : IRequest<bool>;
    }
}
