using Application.Modules.FileIntegration.Queries;
using Entities.Models.Request;
using Entities.Models.Response;
using Interfaces;
using MediatR;

namespace Application.Modules.FileIntegration.Handler
{
    public class GetHeaderConfigurationHandler(IFileIntegration repository) : IRequestHandler<GetHeaderConfigurationQuery, Response>
    {
        private readonly IFileIntegration _repository = repository;

        public async Task<Response> Handle(GetHeaderConfigurationQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetPagedListAsyncHeader(request.Request);
        }
    }
}
