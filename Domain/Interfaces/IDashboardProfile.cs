using DTOs.DashboardProfiles;
using Entities.Models.DashboardProfile;

namespace Interfaces
{
    public interface IDashboardProfile
    {
        Task<IEnumerable<DashboardProfileModel>> GetAll();
        Task<DashboardProfileDTO?> GetById(int id);
        Task<bool> IsDashboardProfileExistsAsync(string name, int id);
        Task<int> Create(DashboardProfileModel profile);
        Task<bool> Update(DashboardProfileModel profile);
        Task<bool> Delete(int id);
        Task<List<DashboardUsage>> GetUsage(int dashboardId);
    }
}
