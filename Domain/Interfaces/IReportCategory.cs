using DTOs.ReportCategory;
using Entities.Models.ReportCategory;
using Entities.Models.Request;
using Entities.Models.Response;

namespace Interfaces
{
    public interface IReportCategory
    {
        Task<int> Create(ReportCategoryModel report);
        Task<ReportCategoryModel?> GetByName(string? name);
        Task<ReportCategoryDto?> GetById(int id);
        Task<bool> Update(ReportCategoryModel report);
        Task<bool> Delete(int id);
        Task<Response> GetPagedListAsync(Request request);
        Task<IEnumerable<ReportCategoryDto>> GetAll();
        Task<IEnumerable<ParentCategoryDto>> GetParentCategories(int? currentId = null);
        Task<List<Dictionary<string, object>>> GetCategoryUsage(int categoryId);

    }
}