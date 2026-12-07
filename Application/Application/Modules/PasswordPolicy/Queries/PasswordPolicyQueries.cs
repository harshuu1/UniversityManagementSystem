using DTOs.PasswordPolicy;
using Entities.Models.PasswordPolicy;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.PasswordPolicy.Queries
{
    public class PasswordPolicyQueries
    {
        /// <summary>/// Query to get a specific PasswordPolicy by its unique identifier./// </summary>
        public sealed record GetPasswordPolicyByIdQuery(int Id) : IRequest<PasswordPolicyDto>;
        /// <summary>/// Query to get a list of PasswordPolicies based on request parameters /// </summary> 
        public sealed record GetPasswordPoliciesQuery(Request Request) : IRequest<Response>;
    }
}
