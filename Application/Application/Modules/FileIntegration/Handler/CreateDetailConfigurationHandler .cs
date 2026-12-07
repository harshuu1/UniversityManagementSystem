using Application.Modules.FileIntegration.Commands;
using AutoMapper;
using Entities.Models.FileIntegration;
using Interfaces;
using MediatR;

namespace Application.Modules.FileIntegration.Handler;

public class CreateDetailConfigurationHandler(IFileIntegration _fileIntegration, IMapper mapper) : IRequestHandler<CreateDetailConfigurationCommand, int>
{
    private readonly IMapper _mapper = mapper;

    public async Task<int> Handle(CreateDetailConfigurationCommand request, CancellationToken cancellationToken)
    {
        int count = await _fileIntegration.ValidateDuplicateMapping(request.DetailConfig);
        if (count > 0)
        {
            throw new InvalidOperationException("The selected field is already mapped to another field.");
        }
        var detailModel = _mapper.Map<FileIntegrationDetailModel>(request.DetailConfig);
        return await _fileIntegration.AddDetailConfiguration(detailModel);
    }
}