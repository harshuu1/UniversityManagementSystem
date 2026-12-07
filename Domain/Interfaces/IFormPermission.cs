using DTOs.FormPermission;
using Entities.Models.FormPermission;

namespace Interfaces
{
    public interface IFormPermission
    {
        Task<List<FormPermissionDto>> GetById(int id);
        Task<List<FormPermissionModel>> GetAll();
        Task<List<FormPermissionModel>> GetAllForm();
        Task<FormPermissionModel?> GetByRoleAndForm(int roleId, int formId);

        // Validation methods
        Task<bool> CheckFormExists(int formId);
        Task<bool> CheckPermissionExists(int formId, int roleId);
        Task<bool> CheckPermissionExistsForDelete(int formId, int roleId);
        Task<List<int>> GetChildFormIds(int formId);
        Task ValidatePermission(FormPermissionDto permission, bool isUpdate);


        // CRUD operations
        Task<int> Create(FormPermissionModel permission);
        Task<int> Update(FormPermissionModel permission);
        Task<int> Delete(int formId, int roleId, List<int> childFormIds);
    }
}