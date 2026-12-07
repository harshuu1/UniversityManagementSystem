using Interfaces;
using MediatR;
using static Application.Modules.Link.Commands.LinkCommands;

namespace Application.Modules.Link.Handler
{
    public class DeleteLinkHandler(ILink repository) : IRequestHandler<DeleteLinkCommand, bool>
    {
        private readonly ILink _repository = repository;

        public async Task<bool> Handle(DeleteLinkCommand request, CancellationToken cancellationToken)
        {
            return await _repository.Delete(request.Id);
        }
    }
}
