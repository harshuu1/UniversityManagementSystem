using AutoMapper;
using DTOs.FormPermission;
using Entities.Models.FormPermission;
using Interfaces;
using MediatR;
using static Application.Modules.FormPermission.Queries.FormPermissionQueries;

namespace Application.Modules.FormPermission.Handler;

public class GetFormPermissionByRoleIdHandler(IFormPermission repository, IMapper mapper): IRequestHandler<GetFormPermissionByRoleIdQuery, List<FormPermissionDto>>
{
    public async Task<List<FormPermissionDto>> Handle( GetFormPermissionByRoleIdQuery request, CancellationToken cancellationToken)
    {
        var data = await repository.GetById(request.RoleId);

        if (data == null || data.Count == 0)
            return new List<FormPermissionDto>();

        return mapper.Map<List<FormPermissionDto>>(data);
    }
}
