using System.ComponentModel.DataAnnotations;
using AutoMapper;
using DTOs.FormPermission;
using Entities.Models.FormPermission;
using Interfaces;
using MediatR;
using static Application.Modules.FormPermission.Commands.FormPermissionCommands;

public class CreateFormPermissionHandler(IFormPermission repo, IMapper mapper) : IRequestHandler<CreateFormPermissionCommand, int>
{
   
    public async Task<int> Handle(CreateFormPermissionCommand request, CancellationToken cancellationToken)
    {
        var permission = request.Permission
            ?? throw new ValidationException("Permission data is required.");

        await repo.ValidatePermission(permission, false);

        var entity = mapper.Map<FormPermissionModel>(permission);

        // Return created ID
        int id = await repo.Create(entity);

        return id;
    }
}
