using DTOs.AppSetting;
using Entities.Models.AppSetting;
using Entities.Models.Request;
using Entities.Models.Response;

namespace Interfaces
{
    public interface IAppSetting
    {
        Task<AppSettingDTO?> GetById(int id);
        Task<Response> GetPagedListAsync(Request request);
        Task<bool> IsAppSettingExistsAsync(string name, int id);
        Task<int> Create(AppSettingModel appSetting);
        Task<bool> Update(AppSettingModel appSetting);
        Task<bool> Delete(int id);
    }
}
