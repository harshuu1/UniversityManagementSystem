using Entities.Models.FormPermission;
using Interfaces;
using MediatR;
using static Application.Modules.FormPermission.Queries.FormPermissionQueries;

namespace Application.Modules.FormPermission.Handler
{
    public class GetAllFormsHandler(IFormPermission repository) : IRequestHandler<GetAllFormsQuery, List<FormPermissionModel>>
    {
       

        public async Task<List<FormPermissionModel>> Handle(GetAllFormsQuery request, CancellationToken cancellationToken)
        {
            return await repository.GetAllForm();
        }
    }
}