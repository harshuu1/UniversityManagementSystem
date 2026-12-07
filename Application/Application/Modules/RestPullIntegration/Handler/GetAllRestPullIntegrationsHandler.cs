using Entities.Models.RestPullIntegration;
using Interfaces;
using MediatR;
using static Application.Modules.RestPullIntegration.Queries.RestPullIntegrationQueries;

namespace Application.Modules.RestPullIntegration.Handler
{
    public class GetAllRestPullIntegrationsHandler(IRestPullIntegration _repository)
              : IRequestHandler<GetAllRestPullIntegrationsQuery, List<RestPullIntegrationHeaderModel>>
    {
        

        public async Task<List<RestPullIntegrationHeaderModel>> Handle(
            GetAllRestPullIntegrationsQuery request,
            CancellationToken cancellationToken)
        {
            return (List<RestPullIntegrationHeaderModel>)await _repository.GetAllIntegrations();

           
        }
    }
}