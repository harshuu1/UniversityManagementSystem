using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.Role;
using DTOs.Role;

namespace Interfaces
{
    public interface IRole
    {        
        Task<RoleDTO?> GetById(int id);
        Task<IEnumerable<RoleDTO>> GetByIds(List<int> ids);
        Task<Response> GetPagedListAsync(Request request);
        Task<List<RoleModel>> GetRoleDropdown();
        Task<List<RoleModel>> GetAllRoles();
        Task<RelatedRoleDataDto> GetRoleRelatedData(int roleId);
        Task<bool> IsRoleExistsAsync(string name, int id);
        Task<int> Create(RoleModel role);       
        Task<bool> Update(RoleModel role);
        Task<bool> Delete(int id);

    }
}
