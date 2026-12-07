using Application.Modules.FileIntegration.Commands;
using Interfaces;
using MediatR;

namespace Application.Modules.FileIntegration.Handler;

public class DeleteDetailConfigurationsByHeaderIdHandler(IFileIntegration _repository)
    : IRequestHandler<DeleteDetailConfigurationsByHeaderIdCommand, bool>
{
    public async Task<bool> Handle(DeleteDetailConfigurationsByHeaderIdCommand request, CancellationToken cancellationToken)
    {
        return await _repository.DeleteByHeaderId(request.HeaderId);
    }
}