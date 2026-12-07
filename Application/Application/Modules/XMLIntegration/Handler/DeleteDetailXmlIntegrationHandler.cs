using Interfaces;
using MediatR;
using static Application.Modules.XMLIntegration.Commands.XMLIntegrationCommands;

namespace Application.Modules.XMLIntegration.Handler
{
    // Handler for deleting XmlIntegrationDetail
    public class DeleteDetailXmlIntegrationHandler(IXmlIntegrationRepository repository) : IRequestHandler<DeleteDetailXmlIntegrationCommand, string>
    {
        public async Task<string> Handle(DeleteDetailXmlIntegrationCommand request, CancellationToken cancellationToken)
        {
           return await repository.DeleteDetail(request.Id);
        }
    }
}
