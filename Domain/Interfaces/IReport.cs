using DTOs.Report;
using Entities.Models.Report;
using Entities.Models.Request;
using Entities.Models.Response;

namespace Interfaces
{
    public interface IReport
    {
        public Task<int> Create(ReportModel report);
        public Task<bool> Update(ReportModel report);
        public Task<bool> Delete(int id);
        public Task<IEnumerable<ReportsByTypeQueryDto>> GetAll(bool? flag = false);
        public Task<ReportDto> GetById(int id);
        public Task<Response> GetPagedListAsync(Request request);
        public Task InsertRolesForReport(int reportId, int roleId);
        Task<bool> IsReportExistsAsync(string name, int id);
    }
}
