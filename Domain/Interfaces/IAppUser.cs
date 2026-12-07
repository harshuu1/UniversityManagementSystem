using DTOs.AppUser;
using Entities.Models.AppUser;
using Entities.Models.Request;
using Entities.Models.Response;

namespace Interfaces
{
    public interface IAppUser
    {
        Task<IEnumerable<AppUserModel>> GetAllAppUser();

        Task<AppUserModel> CreateAppUser(AppUserModel appUser);

        Task<bool> UpdateAppUser(AppUserModel appUser);

        Task<bool> DeleteAppUser(int id);

        Task<Response> GetPagedListAsync(Request request);

        Task<AppUserDTO> GetAppUserById(int id);

        Task<IEnumerable<AppUserDTO>> GetAppUserByRoleId(int roleId);

        Task<AppUserModel?> GetUserByEmail(string email);

        Task<int> GetUserByEmailForUpdate(string email, int UserId);

        Task<IEnumerable<AppUserDTO>> GetUsersForRole(int roleId);

        Task<int> AssignUsersToRole(AssignUsersRequest Model);

        //Task<AuthUserModel> AuthenticateUser(string email, string password);
        //Task<string> ChangePasswordAsync(int userId, string newPassword, bool isAdminChange);
        //Task<bool> IsPasswordExpired(int userId);
        //string GenerateJwtToken(AppUserModel user, bool isPasswordExpired);
    }
}