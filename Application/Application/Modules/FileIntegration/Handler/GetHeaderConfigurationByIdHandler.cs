using Application.Modules.FileIntegration.Queries;
using DTOs.FileIntegrations;
using Entities.Models.FileIntegration;
using Interfaces;
using MediatR;

namespace Application.Modules.FileIntegration.Handler;

public class GetHeaderConfigurationByIdHandler(IFileIntegration _repository)
            : IRequestHandler<GetHeaderConfigurationByIdQuery, UpdateHeaderDTO?>
{
    public async Task<UpdateHeaderDTO?> Handle(
        GetHeaderConfigurationByIdQuery request,
        CancellationToken cancellationToken)
        => await _repository.GetHeaderConfigurationById(request.Id);
}