using Application.Modules.FileIntegration.Commands;
using Interfaces;
using MediatR;

namespace Application.Modules.FileIntegration.Handler;

public class DeleteHeaderHandler(IFileIntegration _repository)
    : IRequestHandler<DeleteHeaderCommand, bool>
{
    public async Task<bool> Handle(DeleteHeaderCommand request, CancellationToken cancellationToken)
    {
        return await _repository.DeleteHeaderConfiguration(request.Id);
    }
}