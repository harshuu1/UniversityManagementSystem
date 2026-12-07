using DTOs.FileIntegrations;
using Entities.Models.FileIntegration;
using Entities.Models.Request;
using Entities.Models.Response;

namespace Interfaces
{
    public interface IFileIntegration
    {
        // ================= HEADER CONFIGURATION =================
        Task<bool> DeleteHeaderConfiguration(int id);

        Task<Response> GetPagedListAsyncHeader(Request request);

        Task<IEnumerable<FileIntegrationHeaderModel>> GetAllHeaderConfigurations();

        Task<UpdateHeaderDTO?> GetHeaderConfigurationById(int id);

        public Task<List<FileIntegrationDetailModel>> GetAll();

        public Task<Response> GetPagedListAsyncDetail(Request request, int headerId);

        public Task<bool> Delete(int id);

        Task<bool> DeleteByHeaderId(int headerId);

        public Task<FileIntegrationDetailModel?> GetById(int id);

        Task<List<Dictionary<string, object>>> GetDetailFileIntegrationUsage(int id);

        Task<bool> ValidateDuplicateName(string? name, int iD);

        Task<int> SaveHeader(FileIntegrationHeaderModel config);

        Task<int> UpdateHeader(FileIntegrationHeaderModel config);

        Task<int> AddDetailConfiguration(FileIntegrationDetailModel detailConfig);

        Task<int> UpdateDetailConfiguration(FileIntegrationDetailModel detailConfig);

        Task<int> ValidateDuplicateMapping(CreateDetailDTO detailConfig);
    }
}