using Interfaces;
using MediatR;
using static Application.Modules.Auth.Commands.AuthCommands;

namespace Application.Modules.Auth.Handler;

public class UpdateLastAccessedHandler(IAuth repository) : IRequestHandler<UpdateLastAccessedCommand>
{
    public async Task Handle(UpdateLastAccessedCommand request, CancellationToken cancellationToken) => await repository.UpdateLastAccessedAsync(request.SessionId);
}
