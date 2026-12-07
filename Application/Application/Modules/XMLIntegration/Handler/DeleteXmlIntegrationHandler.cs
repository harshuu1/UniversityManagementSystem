using Interfaces;
using MediatR;
using static Application.Modules.XMLIntegration.Commands.XMLIntegrationCommands;

namespace Application.Modules.XMLIntegration.Handler
{
    // Handler for deleting XmlIntegration
    public class DeleteXmlIntegrationHandler(IXmlIntegrationRepository repository) : IRequestHandler<DeleteXmlIntegrationCommand, bool>
    {
        public async Task<bool> Handle(DeleteXmlIntegrationCommand request, CancellationToken cancellationToken)
        {
            return await repository.DeleteAsync(request.Id);
        }
    }
    
}
