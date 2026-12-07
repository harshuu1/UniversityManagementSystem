using Application.Modules.Role.Commands;
using Interfaces;
using MediatR;

namespace Application.Modules.Role.Handler
{
    public class DeleteRoleHandler(IRole repository) : IRequestHandler<DeleteRoleCommand, bool>
    {
        private readonly IRole _repository = repository;

        public async Task<bool> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
        {
            return await _repository.Delete(request.Id);
        }
    }
}
