using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Entities.Models.RoleFormPermission;
using Microsoft.AspNetCore.Http;

namespace Entities.Models.Auth
{
    public interface IUserInfo
    {
        /// <summary> The unique id of the User.</summary>
        public int? UserId { get; set; }
        /// <summary> The First Name of the User </summary>
        public string? FirstName { get; set; }
        /// <summary> The Last Name of the User </summary>
        public string? LastName { get; set; }
        /// <summary> The Phone No of the User </summary>
        public string? PhoneNo { get; set; }
        /// <summary> The Email of the User </summary>
        public string? Email { get; set; }
        /// <summary> The RoleId of the User </summary>
        public int? RoleId { get; set; }
        public int? PlantId { get; set; }
        public bool IsAdministrator { get; set; }
        /// <summary> The Token of the User Session </summary>
        public string? Token { get; set; }
        /// <summary> The Active Status of the User </summary>
        public bool IsActive { get; set; }
    }
   public class TwoFactorSessionModel
    {
        public Guid SessionId { get; set; }
        public int UserId { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
    public class UserInfo : IUserInfo
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserInfo(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;

            var user = _httpContextAccessor.HttpContext?.User;

            FirstName = user?.Claims.FirstOrDefault(x => x.Type == "firstName")?.Value;
            LastName = user?.Claims.FirstOrDefault(x => x.Type == "lastName")?.Value;
            PhoneNo = user?.Claims.FirstOrDefault(x => x.Type == "phoneNo")?.Value;
            Email = user?.Claims.FirstOrDefault(x => x.Type == "email")?.Value;
            RoleId = Convert.ToInt32(user?.Claims.FirstOrDefault(x => x.Type == "roleId")?.Value ?? "0");
            var plantIdClaim = user?.Claims.FirstOrDefault(x => x.Type == "plantId")?.Value;
            PlantId = int.TryParse(plantIdClaim, out var parsedPlantId) && parsedPlantId > 0 ? parsedPlantId : null;
            IsAdministrator = bool.TryParse(user?.Claims.FirstOrDefault(x => x.Type == "isAdministrator")?.Value, out var isAdm) && isAdm;
            Token = user?.FindFirst("token")?.Value;
            var userIdClaim = user?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            UserId = string.IsNullOrEmpty(userIdClaim) ? null : Convert.ToInt32(userIdClaim);


            foreach (var claim in user?.Claims ?? Enumerable.Empty<Claim>())
            {
                Console.WriteLine($"[CLAIM] {claim.Type} = {claim.Value}");
            }
        }



        /// <summary> The unique id of the User.</summary>
        public int? UserId { get; set; }
        /// <summary> The First Name of the User </summary>
        public string? FirstName { get; set; }
        /// <summary> The Last Name of the User </summary>
        public string? LastName { get; set; }
        /// <summary> The Phone No of the User. </summary>
        public string? PhoneNo { get; set; }
        /// <summary> The Email of the User. </summary>
        public string? Email { get; set; }
        /// <summary> The RoleId of the User.</summary>
        public int? RoleId { get; set; }
        public int? PlantId { get; set; }
        public bool IsAdministrator { get; set; }
        /// <summary> The Token for the User. </summary>
        public string? Token { get; set; }
        /// <summary> The Active Status of the User. </summary>
        public bool IsActive { get; set; }
        /// <summary> The List of the Role Based Permissions. </summary>
        public List<RoleFormPermissionModel>? rolePermissions { get; set; }
    }

}
