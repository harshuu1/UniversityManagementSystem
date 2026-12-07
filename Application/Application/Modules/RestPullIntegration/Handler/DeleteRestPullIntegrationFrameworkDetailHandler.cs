using Interfaces;
using MediatR;
using static Application.Modules.RestPullIntegration.Commands.RestPullIntegrationCommands;

namespace Application.Modules.RestPullIntegration.Handler
{
    public class DeleteRestPullIntegrationFrameworkDetailHandler(IRestPullIntegration _repository)
              : IRequestHandler<DeleteRestPullIntegrationFrameworkDetailCommand, bool>
    {
        

        public async Task<bool> Handle(
            DeleteRestPullIntegrationFrameworkDetailCommand request,
            CancellationToken cancellationToken)
        {

            return await _repository.DeleteRestPullIntegrationFrameworkDetail(request.Id);
             
        }
    }
}
