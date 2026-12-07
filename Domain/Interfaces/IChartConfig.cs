using DTOs.Chart;
using Entities.Models.Chart;
using Entities.Models.Request;
using Entities.Models.Response;

namespace Interfaces
{
    public interface IChartConfig
    {
        Task<IEnumerable<ChartModel>> GetAll();
        Task<ChartConfigrationDto?> GetById(int id);
        Task<List<Dictionary<string, object>>> GetFields(int queryId);
        Task<List<Dictionary<string, object>>> GetUsage(int chartConfigurationId);
        Task<dynamic?> GetConfig(int configId);
        Task<List<dynamic>> RunSql(string sql);
        Task<List<string>> GetMappedFields(int configId);
        Task<Response> GetPagedListAsync(Request request);
        Task<bool> IsChartConfigurationExistsAsync(string displayName, int id);
        Task<int> Create(ChartConfiguration config, List<string> selectedFields);
        Task<bool> Update(ChartConfiguration config, List<string> selectedFields);
        Task<bool> Delete(int id);
    }
}