using Entities.Models.FieldDefination;

namespace Interfaces
{
    public interface IFieldType
    {
        Task<IEnumerable<FieldTypeModel>> GetAllFieldTypesAsync();
        Task<IEnumerable<FieldTypeModel>> GetAllAsync(CancellationToken cancellationToken = default);
    }
}
