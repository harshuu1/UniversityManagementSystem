using Application.Modules.RestPullIntegration.Queries;
using Entities.Models.RestPullIntegration;
using Interfaces;
using MediatR;

namespace Application.Modules.RestPullIntegration.Handler
{
    public class GetTableIdFromHeaderHandler(IRestPullIntegration _repository)
            : IRequestHandler<RestPullIntegrationQueries.GetTableIdFromHeaderQuery, RestPullIntegrationHeaderModel?>
    {
        

        public async Task<RestPullIntegrationHeaderModel?> Handle(
     RestPullIntegrationQueries.GetTableIdFromHeaderQuery request,
     CancellationToken cancellationToken)
        {


            return await _repository.GetTableIdFromHeaderAsync(request.Id);

        
        
        }

    }

}

