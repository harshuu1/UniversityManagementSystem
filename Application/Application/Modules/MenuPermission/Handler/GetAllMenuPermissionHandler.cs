using Entities.Models.MenuPermission;
using Interfaces;
using MediatR;
using static Application.Modules.MenuPermission.Queries.MenuPermissionQueries;

namespace Application.Modules.MenuPermission.Handler
{
    public class GetAllMenuPermissionHandler(IMenuPermission repository) : IRequestHandler<GetAllMenuPermissionQuery, List<MenuPermissionModel>>
    {
        private readonly IMenuPermission _repository = repository;

        public async Task<List<MenuPermissionModel>> Handle(GetAllMenuPermissionQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetAll();
              
        }
    }

}
