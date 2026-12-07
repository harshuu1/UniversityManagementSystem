using DTOs.XmlIntegration;
using Interfaces;
using MediatR;
using static Application.Modules.XMLIntegration.Queries.XmlIntegrationQueries;

namespace Application.Modules.XMLIntegration.Handler
{
    public class GetFieldsByTableIdForIntegrationHandler(IXmlIntegrationRepository repository) : IRequestHandler<GetFieldsByTableIdForIntegrationQuery, IEnumerable<FieldDto>>
    {
        public async Task<IEnumerable<FieldDto>> Handle(GetFieldsByTableIdForIntegrationQuery request, CancellationToken cancellationToken)
        {
            return await repository.GetFieldsByTableId(request.tableId);
        }
    }
}
