
using DTOs.FormPermission;
using Entities.Models.FormPermission;
using MediatR;

namespace Application.Modules.FormPermission.Commands
{
    public class FormPermissionCommands
    {
        // Create FormPermission - returns new ID (int)
        public sealed record CreateFormPermissionCommand(FormPermissionDto Permission) : IRequest<int>;


        // Update FormPermissionCommands
        public sealed record UpdateFormPermissionCommand(FormPermissionDto Permission) : IRequest<bool>;




        // Delete FormPermission - returns boolean
        public sealed record DeleteFormPermissionCommand(int FormId, int RoleId) : IRequest<bool>;

    }
}
