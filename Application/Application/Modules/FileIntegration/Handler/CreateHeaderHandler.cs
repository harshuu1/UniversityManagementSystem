using Application.Modules.FileIntegration.Commands;
using AutoMapper;
using Entities.Models.FileIntegration;
using Interfaces;
using MediatR;
using Services;

namespace Application.Modules.FileIntegration.Handler;

public class CreateHeaderHandler(IFileIntegration _repository, IMapper mapper)
    : IRequestHandler<CreateHeaderCommand, int>
{
    private readonly IMapper _mapper = mapper;

    public async Task<int> Handle(CreateHeaderCommand request, CancellationToken cancellationToken)
    {
        bool isDuplicate = await _repository.ValidateDuplicateName(request.Config.Name, request.Config.ID);
        if (isDuplicate)
            throw new InvalidOperationException(
                $"An integration with the name '{request.Config.Name}' already exists.");

        FileIntegrationHeaderModel headerModel = _mapper.Map<FileIntegrationHeaderModel>(request.Config);
        return await _repository.SaveHeader(headerModel);
    }
}