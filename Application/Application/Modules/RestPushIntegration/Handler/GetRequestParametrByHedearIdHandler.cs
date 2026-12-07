using DTOs.RestPushIntegration;
using Entities.Models.RestPushIntegration;
using Interfaces;
using MediatR;
using static Application.Modules.RestPushIntegration.Queries.RestPushIntegrationQuery;

namespace Application.Modules.RestPushIntegration.Handler
{   
    public class GetRequestParametersByHeaderIdHandler(IRestPushIntegration _repository)
               : IRequestHandler<GetRequestParametersByHeaderIdQuery, List<RequestParameterDTO>>
    {    
        public async Task<List<RequestParameterDTO>> Handle(GetRequestParametersByHeaderIdQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetRequestParametersByHeaderId(request.HeaderId);
        }
    }
}
