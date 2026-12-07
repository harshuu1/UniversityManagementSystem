using Interfaces;
using MediatR;
using static Application.Modules.AppUser.Commands.AppUserCommands;

namespace Application.Modules.AppUser.Handler;

public class DeleteAppUserHandler(IAppUser repository) : IRequestHandler<DeleteAppUserCommand, bool>
{
    public async Task<bool> Handle(DeleteAppUserCommand request, CancellationToken cancellationToken)
    {
        return await repository.DeleteAppUser(request.Id);
    }
}
