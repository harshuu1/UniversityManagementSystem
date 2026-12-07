using Entities.Models.Response;
using Interfaces;
using MediatR;
using static Application.Modules.RestPushIntegration.Queries.RestPushIntegrationQuery;

namespace Application.Modules.RestPushIntegration.Handler
{
    public sealed class GetTaskStatusPagedHandler
        : IRequestHandler<GetTaskStatusPagedQuery, Response>
    {
        private readonly IRestPushIntegration _repository;

        public GetTaskStatusPagedHandler(IRestPushIntegration repository)
        {
            _repository = repository;
        }

        public async Task<Response> Handle(
            GetTaskStatusPagedQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetTaskStatusbyIntegrationIdList(
                request.Request,
                request.IntegrationId,
                request.IntegrationType
            );
        }
    }
}
