using Application.Modules.RestPullIntegration.Queries;
using DTOs.RestPullIntegration;
using Entities.Models.RestPullIntegration;
using Interfaces;
using MediatR;

namespace Application.Modules.RestPullIntegration.Handler
{
    public class GetFieldsByTableIdHandler(IRestPullIntegration _repository): IRequestHandler<RestPullIntegrationQueries.GetFieldsByTableIdQuery,IEnumerable<GetFieldsByTableIdDTO>>
    {
        

        public async Task<IEnumerable<GetFieldsByTableIdDTO>> Handle(
            RestPullIntegrationQueries.GetFieldsByTableIdQuery request,
            CancellationToken cancellationToken)
        {

            return await _repository.GetFieldsByTableIdAsync(request.TableId);

        }
    }
}

