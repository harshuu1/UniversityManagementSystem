using DTOs.ResourceString;
using Entities.Models.Request;
using Entities.Models.ResourceString;
using Entities.Models.Response;

namespace Interfaces
{
    public interface IResourceString
    {
        Task<List<ResourceStringModel>> GetAllFields();
        Task<ResourceStringDto?> GetById(int id);
        Task<Response> GetPagedListAsync(Request request, int languageId = 0);
        Task<List<ResourceTypeModel>> GetTypes();
        Task<IEnumerable<Language>> GetLanguage();
        Task<ResourceStringModel?> GetByTypeAndResource(string typeName, string resourceString, int languageId);
        Task<int?> GetTypeIdByName(string typeName);
        Task<bool> ExistsByResourceStringAsync(string resourceString, int resourceTypeId, int? excludeId = null);
        Task<int> Create(ResourceStringModel fields);
        Task<bool> Update(ResourceStringModel fields);
        Task MarkLanguageAsUpdatedAsync(int? languageId);
        Task<bool> Delete(int id);

    }
}



   

