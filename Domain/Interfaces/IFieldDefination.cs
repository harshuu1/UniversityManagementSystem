using DTOs.FieldDefination;
using Entities.Models.FieldDefination;

namespace Interfaces
{
    public interface IFieldDefination
    {
        Task<IEnumerable<FieldDefinitionDto>> GetNamesByTableId(int tableId);
    }
}