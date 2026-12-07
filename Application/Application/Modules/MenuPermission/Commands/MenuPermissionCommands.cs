using DTOs.MenuPermission;
using Entities.Models.MenuPermission;
using MediatR;

namespace Application.Modules.MenuPermission.Commands
{
    public class MenuPermissionCommands
    {
        // Create, Update, Delete MenuPermission
        public sealed record AddUpdateMenuPermissionCommand(UpdateMenuPermissionDto Model) : IRequest<bool>;
    }
}
