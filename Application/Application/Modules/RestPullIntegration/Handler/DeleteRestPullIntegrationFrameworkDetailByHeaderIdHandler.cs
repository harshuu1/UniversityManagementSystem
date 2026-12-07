using Interfaces;
using MediatR;
using static Application.Modules.RestPullIntegration.Commands.RestPullIntegrationCommands;

namespace Application.Modules.RestPullIntegration.Handler
{
    public class DeleteRestPullIntegrationFrameworkDetailByHeaderIdHandler(IRestPullIntegration _repository)
            : IRequestHandler<DeleteRestPullIntegrationFrameworkDetailByHeaderIdCommand, bool>
    {
     

        public async Task<bool> Handle(
            DeleteRestPullIntegrationFrameworkDetailByHeaderIdCommand request,
            CancellationToken cancellationToken)
        {
           
            return await _repository.DeleteRestPullIntegrationFrameworkDetailByHeaderId(request.Id);

        }
    }

}
