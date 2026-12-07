using DTOs.ValueMapper;
using Entities.Models.ValueMapper;

namespace Interfaces
{
    public interface IValueMapper
    {
        Task<List<int>> GetValueMapperAsync(ValueMapperDTO valueMapper);
    }
}
