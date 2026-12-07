using Entities.Models.Response;
using Interfaces;
using MediatR;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.RestPushIntegration.Queries.RestPushIntegrationQuery;

namespace Application.Modules.RestPushIntegration.Handler
{
    public class GetDetailConfigurationHandler(IRestPushIntegration _repository) : IRequestHandler<GetDetailConfigurationQuery, Response>
    {
        public async Task<Response> Handle(GetDetailConfigurationQuery request, CancellationToken cancellationToken)
        {

            if (request.HeaderId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(request.HeaderId),"Invalid Integration Framework Header ID provided.");
            }

            if (request.Request == null)
            {
                throw new ValidationException("Request data is required.");
            }

            return await _repository.GetPagedListAsyncDetail(request.Request, request.HeaderId, request.DetailTableId, request.detailQueryId);

        }
    }
}
