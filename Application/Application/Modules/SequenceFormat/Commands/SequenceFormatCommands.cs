
using DTOs.SequenceFormat;
using MediatR;

namespace Application.Modules.SequenceFormat.Commands
{
    public class SequenceFormatCommands
    {
        // Create SequenceFormat
        public sealed record CreateSequenceFormatCommand(SequenceFormatDTO Model) : IRequest<int>;
        // Update SequenceFormat
        public sealed record UpdateSequenceFormatCommand(int Id, SequenceFormatDTO Model) : IRequest<bool>;
        // Delete SequenceFormat
        public sealed record DeleteSequenceFormatCommand(int Id) : IRequest<bool>;
    }
}

