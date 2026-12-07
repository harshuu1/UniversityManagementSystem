using DTOs.RestPushIntegration;
using Entities.Models.PredefinedQuery;
using Interfaces;
using MediatR;
using static Application.Modules.RestPushIntegration.Queries.RestPushIntegrationQuery;

namespace Application.Modules.RestPushIntegration.Handler
{
    public class GetByQueryTypeNameHandler(IRestPushIntegration _repository) : IRequestHandler<GetByQueryTypeNameQuery, List<PredefinedQueryDto>>
    {
        public async Task<List<PredefinedQueryDto>> Handle(GetByQueryTypeNameQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetByQueryTypeName();
        }
    }

}
