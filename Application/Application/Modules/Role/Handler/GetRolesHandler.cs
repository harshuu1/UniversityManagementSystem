using Application.Modules.Role.Queries;
using Entities.Models.Response;
using Interfaces;
using MediatR;

namespace Application.Modules.Role.Handler
{
    public class GetRolesHandler(IRole repository) : IRequestHandler<GetRolesQuery, Response>
    {
        private readonly IRole _repository = repository;

        public async Task<Response> Handle(GetRolesQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetPagedListAsync(request.Request);
        }
    }
}
