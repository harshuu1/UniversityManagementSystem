using DTOs.Document;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Application.Modules.Document.Commands
{
    public class DocumentCommands
    {
        // Create Command
        public sealed record CreateDocumentCommand(DocumentDto Document) : IRequest<int>;

        // Update Command
        public sealed record UpdateDocumentCommand(DocumentDto Document) : IRequest<bool>;

        // Delete Command.
        public sealed record DeleteDocumentCommand(int Id) : IRequest<bool>;
    }
}
