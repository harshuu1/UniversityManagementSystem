using DTOs.ScopeFields;
using Entities.Models.ScopeFields;
using Entities.Models.Table;

namespace Interfaces
{
    public interface IScopeField
    {
        public Task<ScopeFieldsModel> GetScopedTableData(int tableId);
        public Task<List<TableModel>> GetTableswithIsLookup();

        public Task SaveScope(List<ScopeFieldSaveDTO> scopes);

        public Task<List<ScopeFieldSaveDTO>> GetSavedScopeByUserIdAsync(int userId);


    }
}
