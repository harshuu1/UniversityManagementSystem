using DTOs.Predefiend_Query_Parameter;
using Entities.Models.PredefinedQuery;

namespace Interfaces
{
    public interface IPredefinedQueryParameter
    {
        Task<IEnumerable<PredefinedQueryParameterModel>> GetAll();
        Task<IEnumerable<PredefinedQueryParameterDto>> GetByQueryId(int predefinedQueryId);
        Task<PredefinedQueryParameterDto?> GetById(int id);
        Task BulkInsertOrUpdate(IEnumerable<PredefinedQueryParameterModel> PredefinedQueryParameter);
        Task<int> Create(PredefinedQueryParameterModel param);
        Task<bool> Update(PredefinedQueryParameterModel param);
        Task<int> Delete(int id);
        Task DeleteParametersNotInList(int predefinedQueryId, List<int> keepIds);
    }
}
