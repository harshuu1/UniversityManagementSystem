using Application.Modules.RestPullIntegration.Queries;
using Entities.Models.RestPullIntegration;
using Interfaces;
using MediatR;

namespace Application.Modules.RestPullIntegration.Handler
{
    public class GetRequestParametersByHeaderIdHandler(IRestPullIntegration _repository) : IRequestHandler<RestPullIntegrationQueries.GetRequestParametersByHeaderIdQuery, IEnumerable<RequestParameter>>
    {
        

        public async Task<IEnumerable<RequestParameter>> Handle( RestPullIntegrationQueries.GetRequestParametersByHeaderIdQuery request,CancellationToken cancellationToken)
        {
            return await _repository.GetRequestParametersByHeaderId(request.HeaderId);            
        }
    }
}
