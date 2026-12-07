using Interfaces;
using MediatR;
using static Application.Modules.Auth.Commands.AuthCommands;

namespace Application.Modules.Auth.Handler;

public class InvalidateSessionHandler(IAuth repository) : IRequestHandler<InvalidateSessionCommand, bool>
{
    public async Task<bool> Handle(InvalidateSessionCommand request, CancellationToken cancellationToken) => await repository.InvalidateSessionAsync(request.SessionId);
}
