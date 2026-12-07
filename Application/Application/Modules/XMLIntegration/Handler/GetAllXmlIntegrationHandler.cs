using DTOs.XmlIntegration;
using Interfaces;
using MediatR;
using static Application.Modules.XMLIntegration.Queries.XmlIntegrationQueries;

namespace Application.Modules.XMLIntegration.Handler
{
    public class GetAllXmlIntegrationHandler(IXmlIntegrationRepository repository) : IRequestHandler<GetAllXmlIntegrationQuery, IEnumerable<XmlIntegrationDto>>
    {
        public async Task<IEnumerable<XmlIntegrationDto>> Handle(GetAllXmlIntegrationQuery request, CancellationToken cancellationToken)
        {
            return await repository.GetAllAsync();
        }
    }
}
