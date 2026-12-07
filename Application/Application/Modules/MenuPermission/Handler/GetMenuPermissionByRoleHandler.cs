using DTOs.MenuPermission;
using Entities.Models.MenuPermission;
using Interfaces;
using MediatR;
using static Application.Modules.MenuPermission.Queries.MenuPermissionQueries;

namespace Application.Modules.MenuPermission.Handler
{
    public class GetMenuPermissionByRoleHandler(IMenuPermission repository) : IRequestHandler<GetMenuPermissionByRoleQuery, List<MenuPermissionDto>>
    {
        private readonly IMenuPermission _repository = repository;

        public async Task<List<MenuPermissionDto>> Handle(GetMenuPermissionByRoleQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetByRoleId(request.RoleId);
                
        }
    }

}
