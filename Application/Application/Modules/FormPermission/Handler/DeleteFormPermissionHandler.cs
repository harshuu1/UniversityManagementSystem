using Interfaces;
using MediatR;
using static Application.Modules.FormPermission.Commands.FormPermissionCommands;

public class DeleteFormPermissionHandler(IFormPermission _repository) : IRequestHandler<DeleteFormPermissionCommand, bool>
{
   

    public async Task<bool> Handle(DeleteFormPermissionCommand request, CancellationToken cancellationToken)
    {
       
        int affected = await _repository.Delete( request.FormId,request.RoleId,new List<int>()); 

        return affected > 0;
    }
}
