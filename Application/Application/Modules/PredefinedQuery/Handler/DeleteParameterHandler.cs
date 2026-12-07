using Interfaces;
using MediatR;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.PredefinedQuery.Commands.PredefinedQueryParameterCommands;

namespace Application.Modules.PredefinedQuery.Handler
{
    public class DeleteParameterHandler(IPredefinedQueryParameter repo) : IRequestHandler<DeleteParameterCommand, bool>
    {
        private readonly IPredefinedQueryParameter _repo = repo;

        public async Task<bool> Handle(DeleteParameterCommand request, CancellationToken cancellationToken)
        {
            if (request == null)
                throw new ValidationException("Delete parameter request is required.");

            var result = await _repo.Delete(request.Id);

            if (result <= 0)
                throw new InvalidOperationException($"Failed to delete parameter with ID {request.Id}.");

            return true;
        }
    }
}
