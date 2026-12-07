using Interfaces;
using MediatR;
using static Application.Modules.SequenceFormat.Commands.SequenceFormatCommands;

namespace Application.Modules.SequenceFormat.Handler
{
    public class DeleteSequenceFormatHandler(ISequenceFormat repository): IRequestHandler<DeleteSequenceFormatCommand, bool>
    {
        private readonly ISequenceFormat _repository = repository;

        public async Task<bool> Handle(DeleteSequenceFormatCommand request, CancellationToken cancellationToken)
        {
            return (await _repository.Delete(request.Id)) ;
        }
    }
}
