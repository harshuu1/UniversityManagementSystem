using Interfaces;
using MediatR;
using static Application.Modules.RestPushIntegration.Commands.RestPushIntegrationCommand;

namespace Application.Modules.RestPushIntegration.Handler
{
    public class DeleteRequestParametersByIdHandler(IRestPushIntegration _repository) : IRequestHandler<DeleteRequestParameterCommand, bool>
    {
        public async Task<bool> Handle(DeleteRequestParameterCommand request, CancellationToken cancellationToken)
        {
            if (request.Id <= 0)
                throw new ArgumentOutOfRangeException(nameof(request.Id),"Invalid ID provided.");


            return await _repository.DeleteRequestParameter(request.Id);
        }
    }
}