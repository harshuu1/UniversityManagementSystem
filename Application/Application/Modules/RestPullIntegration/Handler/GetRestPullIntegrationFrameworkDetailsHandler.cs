using Entities.Models.Response;
using Interfaces;
using MediatR;
using static Application.Modules.RestPullIntegration.Queries.RestPullIntegrationQueries;

namespace Application.Modules.RestPullIntegration.Handler
{
    public class GetRestPullIntegrationFrameworkDetailsHandler(IRestPullIntegration _repository)
                : IRequestHandler<GetRestPullIntegrationFrameworkDetailsQuery, Response>
    {
        

        public async Task<Response> Handle(
     GetRestPullIntegrationFrameworkDetailsQuery request,
     CancellationToken cancellationToken)
        {


            return await _repository.GetPagedListAsyncDetail(request.Request, request.Id,request.DetailTableId);

            

        }

    }
}
