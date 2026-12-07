using Interfaces;
using MediatR;
using static Application.Modules.ResourceString.Commands.ResourceStringCommands;

namespace Application.Modules.ResourceString.Handler
{
    public class DeleteResourceStringHandler(IResourceString repository) : IRequestHandler<DeleteResourceStringCommand, bool>
    {
        private readonly IResourceString _repository = repository;

        public async Task<bool> Handle(DeleteResourceStringCommand request, CancellationToken cancellationToken)
        {
            var data = await _repository.GetById(request.Id);
            var result = await _repository.Delete(request.Id);
            if (result)
            {
                await _repository.MarkLanguageAsUpdatedAsync(data!.LanguageId);
            }
            return result;
        }

    }
}
