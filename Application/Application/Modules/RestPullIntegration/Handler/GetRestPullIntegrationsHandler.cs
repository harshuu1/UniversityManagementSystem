using Entities.Models.Response;
using Interfaces;
using MediatR;
using static Application.Modules.RestPullIntegration.Queries.RestPullIntegrationQueries;

namespace Application.Modules.RestPullIntegration.Handler
{
    public class GetRestPullIntegrationsHandler(IRestPullIntegration _repository)
              : IRequestHandler<GetRestPullIntegrationsQuery, Response>
    {
       

        public async Task<Response> Handle(
    GetRestPullIntegrationsQuery request,
    CancellationToken cancellationToken)
        {
           

            return await _repository.GetPagedListAsyncHeader(request.Request);

        }

    }
}
