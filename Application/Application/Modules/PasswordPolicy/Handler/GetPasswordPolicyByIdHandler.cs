using DTOs.PasswordPolicy;
using Entities.Models.PasswordPolicy;
using Interfaces;
using MediatR;
using static Application.Modules.PasswordPolicy.Queries.PasswordPolicyQueries;

namespace Application.Modules.PasswordPolicy.Handler
{
    public class GetPasswordPolicyByIdHandler(IPasswordPolicy repository) : IRequestHandler<GetPasswordPolicyByIdQuery, PasswordPolicyDto?>
    {
        private readonly IPasswordPolicy _repository = repository;

        public async Task<PasswordPolicyDto?> Handle(GetPasswordPolicyByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetById(request.Id);
        }
    }
}
