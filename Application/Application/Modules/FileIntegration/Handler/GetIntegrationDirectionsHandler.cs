using Application.Modules.FileIntegration.Queries;
using Entities.Enums;
using MediatR;

namespace Application.Modules.FileIntegration.Handler
{
    public class GetIntegrationDirectionsHandler
        : IRequestHandler<GetIntegrationDirectionsQuery, IEnumerable<object>>
    {
        public async Task<IEnumerable<object>> Handle(GetIntegrationDirectionsQuery request, CancellationToken cancellationToken)
        {
            await Task.Yield(); 

            var list = Enum.GetValues(typeof(IntegrationDirection)).Cast<IntegrationDirection>()
                .Select(e => new
                {
                    text = e.ToString(),
                    value = (int)e
                })
                .ToList();

            return list;
        }
    }
}
