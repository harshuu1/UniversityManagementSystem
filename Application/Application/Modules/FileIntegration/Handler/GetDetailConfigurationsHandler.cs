using Application.Modules.FileIntegration.Queries;
using Interfaces;
using MediatR;

namespace Application.Modules.FileIntegration.Handler
{
    public class GetDetailConfigurationsHandler(IFileIntegration repository)
                : IRequestHandler<GetDetailConfigurationsQuery, object>
    {
        private readonly IFileIntegration _repository = repository;

        public async Task<object> Handle(GetDetailConfigurationsQuery request, CancellationToken cancellationToken)
        {
            var result = await _repository.GetPagedListAsyncDetail(request.Request, request.HeaderId);
            return result.ToResult();
        }
    }
}
