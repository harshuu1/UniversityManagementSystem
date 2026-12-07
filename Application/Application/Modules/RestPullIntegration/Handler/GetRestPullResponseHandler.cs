using Interfaces;
using MediatR;
using static Application.Modules.RestPullIntegration.Queries.RestPullIntegrationQueries;

namespace Application.Modules.RestPullIntegration.Handler
{
    public class GetRestPullResponseHandler(IRestPullIntegration _repository) : IRequestHandler<GetRestPullResponseQuery, string?>
    {
     public async Task<string?> Handle( GetRestPullResponseQuery request, CancellationToken cancellationToken)

        {
            return await _repository.GetRestPullResponse(request.Id);
        }

    }
}
