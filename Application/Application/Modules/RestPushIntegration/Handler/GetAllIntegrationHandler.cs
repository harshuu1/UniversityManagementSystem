using Entities.Models.Response;
using Interfaces;
using MediatR;
using static Application.Modules.RestPushIntegration.Queries.RestPushIntegrationQuery;

namespace Application.Modules.RestPushIntegration.Handler
{
    public class GetAllIntegrationHandler(IRestPushIntegration _repository) : IRequestHandler<GetIntegrations, Response>
    {
        public async Task<Response> Handle(GetIntegrations request, CancellationToken cancellationToken)
        {
            return await _repository.GetPagedListAsync(request.Request);
        }
    }
}
