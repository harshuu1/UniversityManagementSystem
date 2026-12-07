using DTOs.RestPushIntegration;
using Interfaces;
using MediatR;
using static Application.Modules.RestPushIntegration.Queries.RestPushIntegrationQuery;

namespace Application.Modules.RestPullIntegration.Handler
{
    public class GetDetailByHeaderIdHandler(IRestPushIntegration _repository) : IRequestHandler<GetDetailByHeaderIdQuery, List<RestPushIntegrationDetailDTO?>>
    {
        public async Task<List<RestPushIntegrationDetailDTO?>> Handle(GetDetailByHeaderIdQuery request, CancellationToken cancellationToken)
        {
            return (List<RestPushIntegrationDetailDTO?>)await _repository.GetDetailByHeaderId(request.HeaderId);
        }
    }
}