using DTOs.RestPushIntegration;
using Interfaces;
using MediatR;
using static Application.Modules.RestPushIntegration.Queries.RestPushIntegrationQuery;

namespace Application.Modules.RestPushIntegration.Handler
{
    public class GetHeaderWithDetailsByHeaderIdHandler(IRestPushIntegration _repository) : IRequestHandler<GetHeaderWithDetailsByHeaderIdQuery, List<RestPushIntegrationDetailDTO?>>
    {
        public async Task<List<RestPushIntegrationDetailDTO?>> Handle(GetHeaderWithDetailsByHeaderIdQuery request, CancellationToken cancellationToken)
        {
            return (List<RestPushIntegrationDetailDTO?>)await _repository.GetHeaderWithDetailsByHeaderId(request.HeaderId);
        }
    }
}
