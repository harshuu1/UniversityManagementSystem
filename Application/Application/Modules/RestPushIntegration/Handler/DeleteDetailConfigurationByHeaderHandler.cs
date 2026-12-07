using Interfaces;
using MediatR;
using static Application.Modules.RestPushIntegration.Commands.RestPushIntegrationCommand;

public class DeleteDetailConfigurationByHeaderHandler(IRestPushIntegration _repository) : IRequestHandler<DeleteDetailConfigurationByHeaderCommand, bool>
{
    public async Task<bool> Handle(DeleteDetailConfigurationByHeaderCommand request, CancellationToken cancellationToken)
    {
        if (request.Id <= 0)
            throw new ArgumentOutOfRangeException(nameof(request.Id),"Invalid Header ID.");

        return await _repository.DeleteDetailConfigurationByHeaderId(request.Id);

    }
}
