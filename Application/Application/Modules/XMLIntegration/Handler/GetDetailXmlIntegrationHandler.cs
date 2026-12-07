using DTOs.XmlIntegration;
using Interfaces;
using MediatR;
using static Application.Modules.XMLIntegration.Queries.XmlIntegrationQueries;

namespace Application.Modules.XMLIntegration.Handler
{
    public class GetDetailXmlIntegrationHandler(IXmlIntegrationRepository repository) : IRequestHandler<GetDetailXmlIntegrationQuery, List<XmlIntegrationDetailDTO>>
    {
        public async Task<List<XmlIntegrationDetailDTO>> Handle(GetDetailXmlIntegrationQuery request, CancellationToken cancellationToken)
        {
            return await repository.GetAllDetails();
        }
    }
}
