using Application.Modules.RestPushIntegration.Queries;
using DTOs.RestPushIntegration;
using Entities.Models.RestPushIntegration;
using Interfaces;
using MediatR;

namespace Application.Modules.RestPushIntegration.Handler
{
    public class GetFieldsByTableIdHandler(IRestPushIntegration _repository)
               : IRequestHandler<RestPushIntegrationQuery.GetFieldsByTableIdQuery, List<GetFieldsByTableIdDTO>>
    { 
        public async Task<List<GetFieldsByTableIdDTO>> Handle(RestPushIntegrationQuery.GetFieldsByTableIdQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetFieldsByTableId(request.TableId);
        }
    }
}
