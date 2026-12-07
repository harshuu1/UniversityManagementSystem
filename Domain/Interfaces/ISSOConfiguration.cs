using DTOs.SSOConfiguration;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.SSOConfiguration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    public interface ISSOConfiguration
    {
        Task<List<SSOConfigurationModel>> GetAllSSOConfigurationAsync();
        Task<List<Entities.Models.SSOSettings.SSOSettingsModel>> GetSSOSettingConfigurationAsync();
        Task<Response> GetSSOConfigurationAsync(Request request);
        Task<SSOConfigurationDto> GetSSOConfigurationByIdAsync(int id);
        Task<int> CreateSSOConfigurationAsync(SSOConfigurationModel config);
        Task<bool> UpdateSSOConfigurationAsync(SSOConfigurationModel config);
        Task<bool> DeleteSSOConfigurationAsync(int id);
    }
}
