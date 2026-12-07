using DTOs.XmlIntegration;
using Interfaces;
using MediatR;
using static Application.Modules.XMLIntegration.Queries.XmlIntegrationQueries;

namespace Application.Modules.XMLIntegration.Handler
{
    public class GetDetailTableHandler(IXmlIntegrationRepository repository) : IRequestHandler<GetDetailTableQuery, IEnumerable<DetailTableDto>>
    {
        public async Task<IEnumerable<DetailTableDto>> Handle(GetDetailTableQuery request, CancellationToken cancellationToken)
        {
            return await repository.GetDetailTable(request.TableId);
        }
    }
}