using DTOs.SequenceFormat;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.SequenceFormat;

namespace Interfaces
{
    public interface ISequenceFormat
    {
        Task<IEnumerable<SequenceFormatModel>> GetAll();
        //Task<SequenceFormatDTO?> GetById(int id);
        Task<SequenceFormatModel?> GetById(int id);

        Task<Response> GetPagedListAsync(Request request);
        Task<bool> ExistsByName(string sequenceName, int? excludeId = null);
        Task<int> Create(SequenceFormatModel format);
        Task<bool> Update(SequenceFormatModel format);
        Task<bool> Delete(int id);

    }
}
