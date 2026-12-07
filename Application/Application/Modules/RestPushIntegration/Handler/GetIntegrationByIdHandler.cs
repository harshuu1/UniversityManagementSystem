using DTOs.RestPushIntegration;
using Entities.Models.RestPushIntegration;
using Interfaces;
using MediatR;
using static Application.Modules.RestPushIntegration.Queries.RestPushIntegrationQuery;

namespace Application.Modules.RestPushIntegration.Handler
{
    public class GetIntegrationByIdHandler(IRestPushIntegration _repository) : IRequestHandler<GetIntegrationByIdQuery, RestPushIntegrationDTO?>
    {
        public async Task<RestPushIntegrationDTO?> Handle(GetIntegrationByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetIntegrationById(request.Id);
        }
    }
}
