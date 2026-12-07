using Application.Modules.Role.Queries;
using Entities.Models.Role;
using Interfaces;
using MediatR;

namespace Application.Modules.Role.Handler
{
    public class GetAllRolesHandler(IRole repository) : IRequestHandler<GetAllRolesQuery, List<RoleModel>>
    {
        private readonly IRole _repository = repository;

        public async Task<List<RoleModel>> Handle(GetAllRolesQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetAllRoles();
        }
    }
}
