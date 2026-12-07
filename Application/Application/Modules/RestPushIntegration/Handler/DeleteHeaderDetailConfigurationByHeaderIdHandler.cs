using Interfaces;
using MediatR;
using static Application.Modules.RestPushIntegration.Commands.RestPushIntegrationCommand;

namespace Application.Modules.RestPushIntegration.Handler
{
    public class DeleteHeaderDetailConfigurationByHeaderIdHandler(IRestPushIntegration _repository) : IRequestHandler<DeleteHeaderDetailConfigurationByHeaderIdCommand, bool>
    {
        public async Task<bool> Handle(DeleteHeaderDetailConfigurationByHeaderIdCommand request, CancellationToken cancellationToken)
        {
            if (request.Id <= 0)
                throw new ArgumentOutOfRangeException(nameof(request.Id), "Invalid Header ID.");

            return await _repository.DeleteHeaderDetailConfigurationByHeaderId(request.Id);

        }
    }

}
