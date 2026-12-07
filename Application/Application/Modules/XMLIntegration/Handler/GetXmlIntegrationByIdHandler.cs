using DTOs.XmlIntegration;
using Interfaces;
using MediatR;
using static Application.Modules.XMLIntegration.Queries.XmlIntegrationQueries;

namespace Application.Modules.XMLIntegration.Handler
{
    public class GetXmlIntegrationByIdHandler(IXmlIntegrationRepository repository) : IRequestHandler<GetXmlIntegrationByIdQuery, XmlIntegrationDto>
    {
        public async Task<XmlIntegrationDto> Handle(GetXmlIntegrationByIdQuery request, CancellationToken cancellationToken)
        {
            return await repository.GetByIdAsync(request.Id);
        }
    }
}

