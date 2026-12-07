using Application.Modules.FileIntegration.Queries;
using Entities.Models.FileIntegration;
using Interfaces;
using MediatR;

namespace Application.Modules.FileIntegration.Handler
{
    public class GetAllHeaderConfigurationsHandler(IFileIntegration repository)
                : IRequestHandler<GetAllHeaderConfigurationsQuery, IEnumerable<FileIntegrationHeaderModel>>
    {
        private readonly IFileIntegration _repository = repository;

        public async Task<IEnumerable<FileIntegrationHeaderModel>> Handle(GetAllHeaderConfigurationsQuery request, CancellationToken cancellationToken)
        {
           return await _repository.GetAllHeaderConfigurations();
        }
    }
}
