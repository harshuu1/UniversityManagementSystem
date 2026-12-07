using Entities.Models.UI;

namespace Interfaces
{
    public interface IUserUIPreference
    {
        Task<UserUIPreferenceModel> GetByUserIdAsync(int userId);
        Task<UserUIPreferenceModel> UpsertAsync(int userId, UserUIPreferenceModel model);
    }
}
