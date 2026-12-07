using Interfaces;
using MediatR;
using static Application.Modules.RestPullIntegration.Commands.RestPullIntegrationCommands;

namespace Application.Modules.RestPullIntegration.Handler
{
    public class DeleteRestPullIntegrationHandler(IRestPullIntegration _repository) : IRequestHandler<DeleteRestPullIntegrationCommand, bool>
    {
       

        public async Task<bool> Handle(DeleteRestPullIntegrationCommand request, CancellationToken cancellationToken)
        {

            return await _repository.DeleteIntegration(request.Id);
             
        }
    }
}
