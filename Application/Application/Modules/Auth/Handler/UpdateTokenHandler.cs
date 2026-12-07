using Interfaces;
using MediatR;
using static Application.Modules.Auth.Commands.AuthCommands;

namespace Application.Modules.Auth.Handler;

public class UpdateTokenHandler(IAuth repository) : IRequestHandler<UpdateTokenCommand, bool>
{
    public async Task<bool> Handle(UpdateTokenCommand request, CancellationToken cancellationToken) => await repository.UpdateTokenAsync(request.SessionId, request.NewJwtToken);
}
