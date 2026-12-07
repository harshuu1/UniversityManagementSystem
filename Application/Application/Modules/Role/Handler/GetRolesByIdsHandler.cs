using Application.Modules.Role.Queries;
using DTOs.Role;
using Interfaces;
using MediatR;

namespace Application.Modules.Role.Handler
{
    public class GetRolesByIdsHandler(IRole repository) : IRequestHandler<GetRolesByIdsQuery, List<RoleDTO>>
    {
        private readonly IRole _repository = repository;

        public async Task<List<RoleDTO>> Handle(GetRolesByIdsQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetByIds(request.Ids).ContinueWith(t => t.Result.ToList());
        }
    }
}
