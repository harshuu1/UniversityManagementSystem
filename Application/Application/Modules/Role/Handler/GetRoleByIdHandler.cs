using Application.Modules.Role.Queries;
using DTOs.Role;
using Interfaces;
using MediatR;

namespace Application.Modules.Role.Handler
{
    public class GetRoleByIdHandler(IRole repository) : IRequestHandler<GetRoleByIdQuery, RoleDTO?>
    {
        private readonly IRole _repository = repository;

        public async Task<RoleDTO?> Handle(GetRoleByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetById(request.Id);
        }
    }
}
