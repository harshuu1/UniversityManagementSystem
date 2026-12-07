using DTOs.XmlIntegration;
using Interfaces;
using MediatR;
using static Application.Modules.XMLIntegration.Queries.XmlIntegrationQueries;

namespace Application.Modules.XMLIntegration.Handler
{
    public class GetXmlDetailByIdHandler(IXmlIntegrationRepository repository) : IRequestHandler<GetXmlDetailByIdQuery, List<XmlIntegrationDetailDTO>>
    {
        public async Task<List<XmlIntegrationDetailDTO>> Handle(GetXmlDetailByIdQuery request, CancellationToken cancellationToken)
        {
            return await repository.GetXmlDetailById(request.headerConfigurationId);
        }
    }
}
