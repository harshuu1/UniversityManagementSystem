using System.ComponentModel.DataAnnotations;
using AutoMapper;
using DTOs.FormPermission;
using Entities.Models.FormPermission;
using Interfaces;
using MediatR;
using static Application.Modules.FormPermission.Commands.FormPermissionCommands;

public class UpdateFormPermissionHandler(IFormPermission _repo, IMapper _mapper) : IRequestHandler<UpdateFormPermissionCommand, bool>
{
   

    public async Task<bool> Handle(UpdateFormPermissionCommand request, CancellationToken cancellationToken)
    {
        var permission = request.Permission
            ?? throw new ValidationException("Permission data is invalid.");

        // Validate permission in update mode
        await _repo.ValidatePermission(permission, true);

        // Map to entity model
        var entity = _mapper.Map<FormPermissionModel>(permission);

        // Update record
        var rows = await _repo.Update(entity);

        // Return true if update succeeded, otherwise false
        return rows > 0;
    }
}
