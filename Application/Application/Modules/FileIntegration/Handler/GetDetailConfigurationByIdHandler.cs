using Application.Modules.FileIntegration.Queries;
using Entities.Models.FileIntegration;
using Interfaces;
using MediatR;

namespace Application.Modules.FileIntegration.Handler
{
    public class GetDetailConfigurationByIdHandler(IFileIntegration repository)
                : IRequestHandler<GetDetailConfigurationByIdQuery, FileIntegrationDetailModel?>
    {
        private readonly IFileIntegration _repository = repository;

        public async Task<FileIntegrationDetailModel?> Handle(
            GetDetailConfigurationByIdQuery request,
            CancellationToken cancellationToken)
        {
            return await _repository.GetById(request.Id);
        }
    }
}
