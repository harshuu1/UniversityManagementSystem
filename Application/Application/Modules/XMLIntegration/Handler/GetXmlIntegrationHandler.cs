using Entities.Models.Response;
using Interfaces;
using MediatR;
using static Application.Modules.XMLIntegration.Queries.XmlIntegrationQueries;

namespace Application.Modules.XMLIntegration.Handler
{
    public class GetXmlIntegrationHandler(IXmlIntegrationRepository repository) : IRequestHandler<GetXmlIntegrationQuery, Response>
    {
        public async Task<Response> Handle(GetXmlIntegrationQuery request, CancellationToken cancellationToken)
        {
            return await repository.GetXMLIntegration(request.Request);
        }
    }
}


