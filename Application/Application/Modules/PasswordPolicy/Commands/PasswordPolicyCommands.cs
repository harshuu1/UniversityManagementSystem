using DTOs.PasswordPolicy;
using Entities.Models.PasswordPolicy;
using MediatR;

namespace Application.Modules.PasswordPolicy.Commands
{
    public class PasswordPolicyCommands
    {
        // Create PasswordPolicy
        public sealed record CreatePasswordPolicyCommand(PasswordPolicyModel Policy) : IRequest<int>;
        // Update PasswordPolicy
        public sealed record UpdatePasswordPolicyCommand(PasswordPolicyDto Policy) : IRequest<bool>;
        // Delete PasswordPolicy
        public sealed record DeletePasswordPolicyCommand(int Id) : IRequest<bool>;
    }
}
