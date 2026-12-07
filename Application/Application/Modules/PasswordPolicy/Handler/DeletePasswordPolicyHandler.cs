using Interfaces;
using MediatR;
using static Application.Modules.PasswordPolicy.Commands.PasswordPolicyCommands;

namespace Application.Modules.PasswordPolicy.Handler
{
    public class DeletePasswordPolicyHandler(IPasswordPolicy repository) : IRequestHandler<DeletePasswordPolicyCommand, bool>
    {
        private readonly IPasswordPolicy _repository = repository;

        public async Task<bool> Handle(DeletePasswordPolicyCommand request, CancellationToken cancellationToken)
        {
            return await _repository.Delete(request.Id);
        }
    }
}
