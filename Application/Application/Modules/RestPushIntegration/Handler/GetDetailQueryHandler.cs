using Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using static Application.Modules.RestPushIntegration.Queries.RestPushIntegrationQuery;

namespace Application.Modules.RestPushIntegration.Handler
{
    public class GetDetailQueryHandler(IRestPushIntegration _repository) : IRequestHandler<GetDetailQuery, IActionResult>
    {
        public async Task<IActionResult> Handle(GetDetailQuery request, CancellationToken cancellationToken)
        {
            if (request.QueryId <= 0)
            {
                throw new ArgumentOutOfRangeException("Invalid Query Id Provided");
            }

            var result = await _repository.GetAllDetailQuery(request.QueryId);

            return new OkObjectResult(result);
        }
    }
}