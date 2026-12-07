using Interfaces;
using MediatR;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.AppUser.Commands.AppUserCommands;

namespace Application.Modules.AppUser.Handler;

public class AssignUsersToRoleHandler(IAppUser repository) : IRequestHandler<AssignUsersToRoleCommand, int>
{
    public async Task<int> Handle(AssignUsersToRoleCommand request, CancellationToken cancellationToken)
    {
        if (!(request.Model?.UserIds?.Any() ?? false))
        {
            throw new ValidationException("User is required.");
        }

        if (request.Model.RoleId == 1)
        {
            throw new ArgumentOutOfRangeException(nameof(request.Model.RoleId), "User can't be added.");
        }
        return await repository.AssignUsersToRole(request.Model);
    }
}