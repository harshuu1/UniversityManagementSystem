using DTOs.RestPullIntegration;
using Entities.Models.RestPullIntegration;
using Interfaces;
using MediatR;
using static Application.Modules.RestPullIntegration.Queries.RestPullIntegrationQueries;

namespace Application.Modules.RestPullIntegration.Handler
{
    public class GetRestPullIntegrationByIdHandler(IRestPullIntegration _repository) : IRequestHandler<GetRestPullIntegrationByIdQuery, RestPullIntegrationHeaderDto?>
    {
        public async Task<RestPullIntegrationHeaderDto?> Handle(GetRestPullIntegrationByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetIntegrationById(request.Id);                      
        }

    }
}
