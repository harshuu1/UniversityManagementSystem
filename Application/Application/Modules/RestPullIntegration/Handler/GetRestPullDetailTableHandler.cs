using DTOs.RestPullIntegration;
using Entities.Models.RestPullIntegration;
using Interfaces;
using MediatR;
using static Application.Modules.RestPullIntegration.Queries.RestPullIntegrationQueries;

namespace Application.Modules.RestPullIntegration.Handler
{
    public class GetRestPullDetailTableHandler(IRestPullIntegration _repository)
                : IRequestHandler<GetRestPullDetailTableQuery, IEnumerable<GetDetailTableDTO>>
    {
       
        public async Task<IEnumerable<GetDetailTableDTO>> Handle(
            GetRestPullDetailTableQuery request,
            CancellationToken cancellationToken)
        {


            return await _repository.GetDetailTable(request.TableId);

          
        }
    }
}
