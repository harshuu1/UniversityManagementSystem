using DTOs.Kpi;
using Entities.Models.Kpi;
using Entities.Models.Request;
using Entities.Models.Response;

namespace Interfaces
{
    public interface IKpi
    {
        Task<IEnumerable<KpiModel>> GetAll();
        Task<KpiDto> GetById(int id);
        Task<KpiUsageDto> GetUsage(int kpiId);
        Task<int> Create(KpiModel kpi);
        Task<Response> GetPagedListAsync(Request request);
        Task<KpiModel> GetActualValue(int? kpiId);
        Task<bool> IsKpiExistsAsync(string kpiTitle, int id);
        Task<bool> Update(KpiModel kpi);
        Task<bool> Delete(int id);
    }
}
