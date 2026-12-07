using DTOs.ImportProfile;
using Entities.Models.ImportProfile;
using Entities.Models.Request;
using Entities.Models.Response;

namespace Interfaces
{
    public interface IImportProfile
    {
        Task<IEnumerable<ImportProfileDTO>> GetProfilesByTableIdAsync(int tableId);
        Task<IEnumerable<FieldDefinitionDTO>> GetFieldsByTableId(int tableId);
        Task<ImportProfileDTO?> GetByIdAsync(int id);
        Task<ImportProfileModel?> GetByName(string profileName);
        Task<int> InsertImporter(ImporterModel importProfileFieldMap);
        Task<IEnumerable<ImportProfileFieldModel>> GetByProfileId(int profileId);
        Task<List<Dictionary<string, object>>> GetDataFromTable(int tableID, IEnumerable<ImportProfileFieldModel> orderedFieldList);
        Task<Response> GetImporter(Request request, int id);
        Task<ImporterModel?> DownloadFile(int id);
        Task<bool> IsDuplicate(string name, int? id = null);
        Task<int> Create(ImportProfileModel model);
        Task InsertImportProfileField(ImportProfileFieldModel model);
        Task<string?> GetFieldName(int fieldId, int tableId);
        Task<int?> GetFieldId(string fieldName, int tableId);
        Task<int> Update(ImportProfileModel model);
        Task DeleteImportProfileFields(int profileId);
        Task<ImportProfileDTO?> GetById(int id);
    
        Task<int> Delete(int id);
    }
}