using Entities.Models.FormPermission;
using Interfaces;
using MediatR;
using static Application.Modules.FormPermission.Queries.FormPermissionQueries;
using System;

namespace Application.Modules.FormPermission.Handler
{
    public class GetFormPermissionByRoleAndFormHandler(IFormPermission repository): IRequestHandler<GetFormPermissionByRoleAndFormQuery, FormPermissionModel>
    {
        

        public async Task<FormPermissionModel> Handle(GetFormPermissionByRoleAndFormQuery request, CancellationToken cancellationToken)
        {
            var result = await repository.GetByRoleAndForm(request.RoleId, request.FormId)?? throw new KeyNotFoundException(
            $"Permission not found for RoleId={request.RoleId}, FormId={request.FormId}");

            return result;
        }
    }
}
