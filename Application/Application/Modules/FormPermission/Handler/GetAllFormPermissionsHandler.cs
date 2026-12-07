using Entities.Models.FormPermission;
using Interfaces;
using MediatR;
using static Application.Modules.FormPermission.Queries.FormPermissionQueries;

namespace Application.Modules.FormPermission.Handler
{
    public class GetAllFormPermissionsHandler(IFormPermission repository) : IRequestHandler<GetAllFormPermissionsQuery, List<FormPermissionModel>>
    {
       

        public async Task<List<FormPermissionModel>> Handle(GetAllFormPermissionsQuery request, CancellationToken cancellationToken)
        {
            return await repository.GetAll();
        }
    }
}