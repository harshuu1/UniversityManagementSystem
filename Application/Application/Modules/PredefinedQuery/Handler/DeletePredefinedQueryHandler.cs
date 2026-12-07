using Interfaces;
using MediatR;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.PredefinedQuery.Commands.PredefinedQueryCommands;

namespace Application.Modules.PredefinedQuery.Handler
{
    public class DeletePredefinedQueryHandler(IPredefinedQueryRepository repository): IRequestHandler<DeletePredefinedQueryCommand, bool>
    {
        private readonly IPredefinedQueryRepository _repository = repository;

        public async Task<bool> Handle(DeletePredefinedQueryCommand request, CancellationToken cancellationToken)
        {
            if (request == null)
                throw new ValidationException("Delete predefined query request is required.");

            var result = await _repository.Delete(request.Id);

            if (!result)
                throw new InvalidOperationException($"Failed to delete predefined query with ID {request.Id}.");

            return true;
        }
    }
}
