using DTOs.PasswordPolicy;
using Entities.Models.PasswordPolicy;
using Entities.Models.Request;
using Entities.Models.Response;

namespace Interfaces
{
    public interface IPasswordPolicy
    {
        Task<PasswordPolicyDto?> GetById(int id);
        Task<Response> GetPagedListAsync(Request request);
        Task<int> Create(PasswordPolicyModel passwordPolicy);
        Task<bool> Update(PasswordPolicyModel passwordPolicy);
        Task<bool> Delete(int id);
    }
}