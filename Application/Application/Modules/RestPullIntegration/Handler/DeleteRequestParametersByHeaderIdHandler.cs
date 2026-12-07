using Application.Modules.RestPullIntegration.Commands;
using Interfaces;
using MediatR;

namespace Application.Modules.RestPullIntegration.Handler
{
    public class DeleteRequestParametersByHeaderIdHandler(IRestPullIntegration _repository)
                : IRequestHandler<RestPullIntegrationCommands.DeleteRequestParametersByHeaderIdCommand, bool>
    {
       
        public async Task<bool> Handle(
             RestPullIntegrationCommands.DeleteRequestParametersByHeaderIdCommand request,
            CancellationToken cancellationToken)
        {
          
            return await _repository.DeleteRequestParametersByHeaderId(request.HeaderId);

        }
    }
}
