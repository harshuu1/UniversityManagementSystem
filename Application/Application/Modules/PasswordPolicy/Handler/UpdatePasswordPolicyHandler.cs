using AutoMapper;
using Entities.Models.PasswordPolicy;
using Interfaces;
using MediatR;
using static Application.Modules.PasswordPolicy.Commands.PasswordPolicyCommands;

namespace Application.Modules.PasswordPolicy.Handler
{
    public class UpdatePasswordPolicyHandler(IPasswordPolicy repository, IMapper mapper) : IRequestHandler<UpdatePasswordPolicyCommand, bool>
    {
        private readonly IPasswordPolicy _repository = repository;
        private readonly IMapper _mapper = mapper;

        public async Task<bool> Handle(UpdatePasswordPolicyCommand request, CancellationToken cancellationToken)
        {
            var policy = _mapper.Map < PasswordPolicyModel >(request.Policy);

            if (policy == null)
                throw new Exception("Policy data is required");

            if (policy.LastPassword.ToString().Length > 10)
                throw new Exception("Maximum 10 digits allowed");

            // Duration range validation
            if (policy.Duration < 1 || policy.Duration > 365)
                throw new Exception("Duration must be between 1 and 365 days");


            // Minimum length range validation
            if (policy.MinLength < 8 || policy.MinLength > 256)
                throw new Exception("Minimum length must be between 8 and 256 characters");


            // Maximum length range validation
            if (policy.MaxLength < 8 || policy.MaxLength > 256)
                throw new Exception("Maximum length must be between 8 and 256 characters");


            // Min-Max relation validation
            if (policy.MaxLength < policy.MinLength)
                throw new Exception("Maximum length must be greater than or equal to minimum length");

            return await _repository.Update(policy);
        }
    }
}
