using Entities.Models.Request;
using Entities.Models.Response;
using Interfaces;
using MediatR;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.XMLIntegration.Queries.XmlIntegrationQueries;

namespace Application.Modules.XMLIntegration.Handler
{
    public class GetDetailConfigurationsXmlIntegrationHandler(IXmlIntegrationRepository repository) : IRequestHandler<GetDetailConfigurationsXmlIntegrationQuery, Response>
    {
        public async Task<Response> Handle(GetDetailConfigurationsXmlIntegrationQuery request, CancellationToken cancellationToken)
        {
            if (request == null)
                throw new ApplicationException(nameof(request));

            return await repository.GetDetailConfigurations(request.Request, request.headerId);
        }

    }
}

