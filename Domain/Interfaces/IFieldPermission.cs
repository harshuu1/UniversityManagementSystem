using System.Collections.Generic;
using System.Threading.Tasks;

namespace Interfaces
{
    public interface IFieldPermission
    {
        Task EnsureFieldPermissionSchemaAsync();
        Task<Dictionary<string, string>> GetFieldPermissionsForCurrentUserAsync(string tableName, int? formId = null);
        Task MaskHiddenFieldsAsync<T>(T? model, string tableName, int? formId = null);
        Task MaskHiddenFieldsInListAsync<T>(IEnumerable<T>? items, string tableName, int? formId = null);
        Task MaskHiddenFieldsInResponseAsync(Entities.Models.Response.Response? response, string tableName, int? formId = null);
        Task ApplyCreatePermissionsAsync<T>(T model, string tableName, int? formId = null);
        Task ApplyUpdatePermissionsAsync<T>(T incomingModel, T? existingModel, string tableName, int? formId = null);
    }
}
