using Interfaces;
using MediatR;
using static Application.Modules.PasswordPolicy.Commands.PasswordPolicyCommands;

namespace Application.Modules.PasswordPolicy.Handler
{
    public class CreatePasswordPolicyHandler(IPasswordPolicy repository) : IRequestHandler<CreatePasswordPolicyCommand, int>
    {
        private readonly IPasswordPolicy _repository = repository;

        public async Task<int> Handle(CreatePasswordPolicyCommand request, CancellationToken cancellationToken)
        {
            var policy = request.Policy;

            // Duration validation
            if (policy.Duration < 1 || policy.Duration > 365)
                throw new Exception("Duration must be between 1 and 36500 days.");

            // Minimum Length validation 
            if (policy.MinLength < 8 || policy.MinLength > 256)
                throw new Exception("Minimum length must be between 8 and 256 characters.");

            // Maximum Length validation 
            if (policy.MaxLength < 8 || policy.MaxLength > 256)
                throw new Exception("Maximum length must be between 8 and 256 characters.");

            // Min must not exceed Max
            if (policy.MaxLength < policy.MinLength)
                throw new Exception("Maximum length must be greater than or equal to minimum length.");

            return await _repository.Create(request.Policy);
        }
    }
}
