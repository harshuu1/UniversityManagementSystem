using Interfaces;
using MediatR;
using static Application.Modules.RestPushIntegration.Commands.RestPushIntegrationCommand;

namespace Application.Modules.RestPushIntegration.Handler
{
    public class DeleteDetailConfigurationHandler(IRestPushIntegration _repository) : IRequestHandler<DeleteDetailConfigurationCommand, bool>
    {
        public async Task<bool> Handle(DeleteDetailConfigurationCommand request, CancellationToken cancellationToken)
        {
            if (request.Id <= 0)
                throw new ArgumentOutOfRangeException( nameof(request.Id),"Invalid ID provided.");


            return await _repository.DeleteDetailConfiguration(request.Id);
        }
    }
}
