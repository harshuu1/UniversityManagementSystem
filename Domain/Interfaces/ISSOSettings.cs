using DTOs.SSOSettings;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.SSOSettings;


namespace Interfaces
{
    public interface ISSOSettings
    {
        Task<SSOSettingsDto?> GetByIdSSOSettings(int id);
        Task<IEnumerable<SSOSettingsModel>> GetAllSSOSettings();
        Task<Response> GetSSOSettings(Request request);
        Task<int> CreateSSOSettings(SSOSettingsModel model);
        Task<bool> UpdateSSOSettings(SSOSettingsModel model);
       
    }
}
