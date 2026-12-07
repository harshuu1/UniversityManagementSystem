using Entities.Models.PredefinedQuery;

namespace Interfaces
{
    public interface IQueryType
    {
        Task<IEnumerable<QueryTypeModel>> GetAllAsync();
    }
}
