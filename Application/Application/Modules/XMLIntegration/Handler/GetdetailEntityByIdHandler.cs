using DTOs.XmlIntegration;
using Interfaces;
using MediatR;
using static Application.Modules.XMLIntegration.Queries.XmlIntegrationQueries;

namespace Application.Modules.XMLIntegration.Handler
{
    public class GetdetailEntityByIdHandler(IXmlIntegrationRepository repository) : IRequestHandler<GetdetailEntityByIdQuery, IEnumerable<DetailEntityDto>>
    {
        public async Task<IEnumerable<DetailEntityDto>> Handle(GetdetailEntityByIdQuery request, CancellationToken cancellationToken)
        {
            return await repository.GetDetailEntityByheaderId(request.Id);
        }
    }
}
