using Application.Modules.Role.Queries;
using Entities.Models.Role;
using Interfaces;
using MediatR;

namespace Application.Modules.Role.Handler
{
    public class GetRelatedRoleDataHandler(IRole repository) : IRequestHandler<GetRelatedRoleDataQuery, RelatedRoleDataDto>
    {
        private readonly IRole _repository = repository;

        public async Task<RelatedRoleDataDto> Handle(GetRelatedRoleDataQuery request, CancellationToken cancellationToken)
        {
            var result = await _repository.GetRoleRelatedData(request.RoleId);
            return result;
        }
    }
}
