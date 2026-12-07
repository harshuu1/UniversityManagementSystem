using DTOs.XmlIntegration;
using Interfaces;
using MediatR;
using static Application.Modules.XMLIntegration.Queries.XmlIntegrationQueries;

namespace Application.Modules.XMLIntegration.Handler
{
    public class GetEntityForIntegrationHandler(IXmlIntegrationRepository repository) : IRequestHandler<GetEntityForIntegrationQuery, IEnumerable<EntityDto>>
    {
        public async Task<IEnumerable<EntityDto>> Handle(GetEntityForIntegrationQuery request, CancellationToken cancellationToken)
        {
            return await repository.GetEntity();
        }
    }
}
