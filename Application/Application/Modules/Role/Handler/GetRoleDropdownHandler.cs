using Application.Modules.Role.Queries;
using Entities.Models.Role;
using Interfaces;
using MediatR;

namespace Application.Modules.Role.Handler
{
    public class GetRoleDropdownHandler(IRole repository) : IRequestHandler<GetRoleDropdownQuery, List<RoleModel>>
    {
        private readonly IRole _repository = repository;

        public async Task<List<RoleModel>> Handle(GetRoleDropdownQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetRoleDropdown();    
        }
    }
}
