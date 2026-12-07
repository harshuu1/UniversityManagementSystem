using AutoMapper;
using Entities.Models.MenuPermission;
using Entities.Models.ResourceString;
using Interfaces;
using MediatR;
using static Application.Modules.MenuPermission.Commands.MenuPermissionCommands;

namespace Application.Modules.MenuPermission.Handler
{
    public class AddUpdateMenuPermissionHandler(IMenuPermission repository, IMapper mapper) : IRequestHandler<AddUpdateMenuPermissionCommand, bool>
    {
        private readonly IMenuPermission _repository = repository;
        private readonly IMapper _mapper = mapper;

        public async Task<bool> Handle( AddUpdateMenuPermissionCommand request, CancellationToken cancellationToken)
        {
          
            if (request == null || request.Model.PermissionRoleId == 0)
            {
                return false;
            }
              var menuPermission = _mapper.Map<MenuPermissionModel>(request.Model);
            await _repository.AddUpdatePermissions(menuPermission);
            return true;
        }
    }

}
