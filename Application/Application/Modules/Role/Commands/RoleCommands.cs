using DTOs.Role;
using MediatR;

namespace Application.Modules.Role.Commands
  {
    // Create Role
    public sealed record CreateRoleCommand(RoleDTO Role) : IRequest<int>;
    // Update Role
    public sealed record UpdateRoleCommand(RoleDTO Role) : IRequest<bool>;
    // Delete Role
    public sealed record DeleteRoleCommand(int Id) : IRequest<bool>;
  }
