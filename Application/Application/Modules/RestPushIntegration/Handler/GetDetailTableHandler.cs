using DTOs.RestPushIntegration;
using Entities.Models.RestPushIntegration;
using Interfaces;
using MediatR;
using static Application.Modules.RestPushIntegration.Queries.RestPushIntegrationQuery;

namespace Application.Modules.RestPushIntegration.Handler
{
    public class GetDetailTableHandler(IRestPushIntegration _repository)
        : IRequestHandler<GetDetailTableQuery, List<GetDetailTableDTO>>
    {
        public async Task<List<GetDetailTableDTO>> Handle(GetDetailTableQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetDetailTable(request.TableId);
        }
    }
}

