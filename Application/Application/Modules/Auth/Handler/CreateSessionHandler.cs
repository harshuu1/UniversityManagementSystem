using Entities.Models.AppUser;
using Interfaces;
using MediatR;
using static Application.Modules.Auth.Commands.AuthCommands;

namespace Application.Modules.Auth.Handler;

public class CreateSessionHandler(IAuth repository) : IRequestHandler<CreateSessionCommand, UserSessionModel>
{
    public async Task<UserSessionModel> Handle(CreateSessionCommand request, CancellationToken cancellationToken) => await repository.CreateSessionAsync(request.Request);
}
