using Interfaces;
using MediatR;
using static Application.Modules.XMLIntegration.Commands.XMLIntegrationCommands;

namespace Application.Modules.XMLIntegration.Handler
{
    public class DeleteDetailXmlByHeaderHandler(IXmlIntegrationRepository repository) : IRequestHandler<DeleteDetailByHeaderConfigurationIDCommand, int>
    {
        public async Task<int> Handle(DeleteDetailByHeaderConfigurationIDCommand request, CancellationToken cancellationToken)
        {
            return await repository.DeleteDetailByHeaderConfiguration(request.HeaderConfigurationID);
        }
    }
}
