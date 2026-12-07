
using Application.Modules.SSOConfiguration.Commands;
using Interfaces;
using MediatR;

namespace Application.Modules.SSOConfiguration.Handler;

public class DeleteSSOConfigurationHandler(ISSOConfiguration repository) : IRequestHandler<DeleteSSOConfigurationCommand, bool>
{
    public async Task<bool> Handle(DeleteSSOConfigurationCommand request, CancellationToken cancellationToken)
    {
        return await repository.DeleteSSOConfigurationAsync(request.Id);
    }
}
