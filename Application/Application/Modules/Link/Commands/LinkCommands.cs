using DTOs.Link;
using Entities.Models.Link;
using MediatR;

namespace Application.Modules.Link.Commands
{
    public class LinkCommands
    {
        // create Link
        public sealed record CreateLinkCommand(LinkDto FormLink) : IRequest<int>;
        // Update Link
        public sealed record UpdateLinkCommand(LinkDto FormLink) : IRequest<bool>;
        // Delete Link
        public sealed record DeleteLinkCommand(int Id) : IRequest<bool>;

    }
}

