using Entities.Models.Response;
using Interfaces;
using MediatR;
using static Application.Modules.PasswordPolicy.Queries.PasswordPolicyQueries;

namespace Application.Modules.PasswordPolicy.Handler
{
    public class GetPasswordPoliciesHandler(IPasswordPolicy repository) : IRequestHandler<GetPasswordPoliciesQuery, Response>
    {
        private readonly IPasswordPolicy _repository = repository;

        public async Task<Response> Handle(GetPasswordPoliciesQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetPagedListAsync(request.Request);
        }
    }
}
