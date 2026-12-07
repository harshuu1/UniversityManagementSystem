using DTOs.AppUser;
using Entities.Models.AppUser;
using MediatR;

namespace Application.Modules.AppUser.Commands;

public class AppUserCommands
{
    public sealed record AssignUsersToRoleCommand(AssignUsersRequest Model) : IRequest<int>;
    public sealed record CreateAppUserCommand(AppUserDTO AppUser) : IRequest<int>;
    public sealed record UpdateAppUserCommand(AppUserDTO AppUser) : IRequest<bool>;
    public sealed record DeleteAppUserCommand(int Id) : IRequest<bool>;
}