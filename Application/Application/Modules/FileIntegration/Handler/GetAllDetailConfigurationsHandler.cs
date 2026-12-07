using Application.Modules.FileIntegration.Queries;
using Entities.Models.FileIntegration;
using Interfaces;
using MediatR;

namespace Application.Modules.FileIntegration.Handler
{
    public class GetAllDetailConfigurationsHandler(IFileIntegration repository)
                : IRequestHandler<GetAllDetailConfigurationsQuery, List<FileIntegrationDetailModel>>
    {
        private readonly IFileIntegration _repository = repository;

        public async Task<List<FileIntegrationDetailModel>> Handle(
            GetAllDetailConfigurationsQuery request,
            CancellationToken cancellationToken)
        {
            return await _repository.GetAll();
        }
    }
}
