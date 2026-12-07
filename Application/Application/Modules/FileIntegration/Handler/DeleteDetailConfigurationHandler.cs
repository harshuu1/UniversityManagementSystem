using Application.Modules.FileIntegration.Commands;
using Interfaces;
using MediatR;

namespace Application.Modules.FileIntegration.Handler;

public class DeleteDetailConfigurationHandler(IFileIntegration _repository)
    : IRequestHandler<DeleteDetailConfigurationCommand, bool>
{
  
    public async Task<bool> Handle(DeleteDetailConfigurationCommand request, CancellationToken cancellationToken)
    {
        return await _repository.Delete(request.Id);
    }
}
