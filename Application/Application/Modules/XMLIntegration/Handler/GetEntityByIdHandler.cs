using DTOs.XmlIntegration;
using Interfaces;
using MediatR;
using static Application.Modules.XMLIntegration.Queries.XmlIntegrationQueries;

namespace Application.Modules.XMLIntegration.Handler
{
    public class GetEntityByIdHandler(IXmlIntegrationRepository repository) : IRequestHandler<GetEntityByIdQuery, XmlIntegrationDto>
    {
        public async Task<XmlIntegrationDto> Handle(GetEntityByIdQuery request, CancellationToken cancellationToken)
        {
            return await repository.GetEntityByIdAsync(request.Id);
        }
    }
}
