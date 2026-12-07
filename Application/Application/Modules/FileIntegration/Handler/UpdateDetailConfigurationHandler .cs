using Application.Modules.FileIntegration.Commands;
using AutoMapper;
using Entities.Models.FileIntegration;
using Interfaces;
using MediatR;

namespace Application.Modules.FileIntegration.Handler;

public class UpdateDetailConfigurationHandler(IFileIntegration _fileIntegration, IMapper mapper)
            : IRequestHandler<UpdateDetailConfigurationCommand, int>
{
    private readonly IMapper _mapper = mapper;

    public async Task<int> Handle(UpdateDetailConfigurationCommand request, CancellationToken cancellationToken)
    {
        int count = await _fileIntegration.ValidateDuplicateMapping(request.DetailConfig);
        if (count > 0)
        {
            throw new InvalidOperationException("Duplicate mapping found. Please check the configuration.");
        }

        if (request.DetailConfig.ID <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(request.DetailConfig.ID), "ID must be greater than zero for an update operation.");

        }


        var detail = _mapper.Map<FileIntegrationDetailModel>(request.DetailConfig);
        return await _fileIntegration.UpdateDetailConfiguration(detail);
    }
}