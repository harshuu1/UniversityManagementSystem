using DTOs.ResourceString;
using Entities.Models.ResourceString;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Application.Modules.ResourceString.Commands
{
    public class ResourceStringCommands
    {
        // Create ResourceString
        public sealed record CreateResourceStringCommand(ResourceStringDto Model) : IRequest<int>;
        // Update ResourceString
        public sealed record UpdateResourceStringCommand(ResourceStringDto Model) : IRequest<bool>;

        // Delete ResourceString
        public sealed record DeleteResourceStringCommand(int Id) : IRequest<bool>;
        // Import ResourceString
        public sealed record ImportResourceStringCommand(IFormFile? File) : IRequest<bool>;
    }
}
