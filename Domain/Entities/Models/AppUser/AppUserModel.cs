namespace Entities.Models.AppUser
{
    public class AppUserModel : CommonFields
    {
        /// <summary> The unique id of the User.</summary>
        public int ID { get; set; }
        /// <summary> The First Name of the User </summary>
        public string? FirstName { get; set; }
        /// <summary> The Last Name of the User </summary>
        public string? LastName { get; set; }
        /// <summary> The Phone No of the User </summary>
        public string? PhoneNo { get; set; }
        /// <summary> The Email of the User </summary>
        public string? Email { get; set; }
        /// <summary> The Password of the User </summary>
        public string? Password { get; set; }
        /// <summary> The RoleId of the User </summary>
        public int? RoleId { get; set; }
        public int? PlantId { get; set; }
        /// <summary> The Last Password Changed Date</summary>
        public DateTime? LastPasswordChanged { get; set; }
        /// <summary> The Administrator status the User </summary>
        public bool IsAdministrator { get; set; }
        /// <summary> The Active Status of the User </summary>
        public bool IsActive { get; set; }
        /// <summary> The Login Status of the User </summary>
        public string? LoginStatus { get; set; }
        /// <summary> The First Password Change Status of the User </summary>
        public bool? IsFirstPasswordChange { get; set; }

        // Two-factor contact and status (persisted)
        public string? TwoFactorEmail { get; set; }
        public string? TwoFactorPhone { get; set; }
        public bool TwoFactorVerified { get; set; }
        public bool IsTwoFactorEnabled { get; set; }  
        public string? TotpSecretEncrypted { get; set; }
        public int FailedOtpAttempts { get; set; } = 0;
        public DateTime? OtpLockedUntil { get; set; }
    }

    public class UpdateUserStatus
    {
        /// <summary> The unique id of the User </summary>
        public int UserId { get; set; }
        /// <summary> The Active Status of the User </summary>
        public bool IsActive { get; set; }
    }

    public class AuthUserModel : CommonFields
    {
        /// <summary> The unique id of the User.</summary>
        public int ID { get; set; }
        /// <summary> The First Name of the User </summary>
        public string? FirstName { get; set; }
        /// <summary> The Last Name of the User </summarysummary>
        public string? LastName { get; set; }
        /// <summary> The Phone No of the User </summary>
        public string? PhoneNo { get; set; }
        /// <summary> The Email of the User </summary>
        public string? Email { get; set; }
        /// <summary> The RoleId of the User </summary>
        public int RoleId { get; set; }
        /// <summary> The Token of the User </summary>
        public string? Token { get; set; }
        /// <summary> The PasswordExpired Status of the User </summary>
        public bool IsPasswordExpired { get; set; }
        /// <summary> The Active Status of the User </summary>
        public bool IsActive { get; set; }
        /// <summary> The First Password Change Status of the User </summary>
        public bool? IsFirstPasswordChange { get; set; }

    }

    public class AssignUsersRequest
    {
        /// <summary> The UserIds Assigned to Role </summary>
        public List<int>? UserIds { get; set; }
        /// <summary> The RoleId in which UserIds are Assigned</summary>
        public int RoleId { get; set; }
    }

    public class ChangePasswordRequest
    {
        /// <summary> The unique id of the User.</summary>
        public int UserId { get; set; }
        /// <summary> The New Password of the User.</summary>
        public string NewPassword { get; set; } = string.Empty;
        /// <summary> The id of the User Session.</summary>
        public Guid SessionId { get; set; }
    }

    // Models/UserSession.cs
    public class UserSessionModel
    {
        /// <summary> The Unique id of the User Session.</summary>
        public Guid SessionId { get; set; }
        /// <summary> The id of the User Session.</summary>
        public int UserId { get; set; }
        /// <summary> The Jwt Token for the User Session.</summary>
        public string? JwtToken { get; set; }
        /// <summary> The Created Date of the User Session.</summary>
        public DateTime CreatedDate { get; set; }
        /// <summary> The Expiry Date of the User Session.</summary>
        public DateTime ExpiryDate { get; set; }
        /// <summary> The RememberMe Status of the User.</summary>
        public bool RememberMe { get; set; }
        /// <summary> The Ip Address of the User.</summary>
        public string? IpAddress { get; set; }
        /// <summary> The UserAgent Value.</summary>
        public string? UserAgent { get; set; }
        /// <summary> The Active Status of the User.</summary>
        public bool IsActive { get; set; }
        /// <summary> The Last Accessed Date of the User.</summary>
        public DateTime? LastAccessedDate { get; set; }
    }

    // DTOs/LoginRequest.cs - Updated
    public class LoginRequest
    {
        /// <summary> The Email of the User </summary>
        public string? Email { get; set; }
        /// <summary> The Password of the User </summary>
        public string? Password { get; set; }
        /// <summary> The RememberMe Status of the User.</summary>
        public bool RememberMe { get; set; } // Add this field
    }

    // Configuration/SessionSettings.cs
    public class SessionSettings
    {
        /// <summary> The Short Session Value in Minutes </summary>
        public int ShortSessionMinutes { get; set; }
        /// <summary> The Long Session Value in Days </summary>
        public int LongSessionDays { get; set; }
    }

    public class JwtSettings
    {
        /// <summary> The Key of the Jwt Settings </summary>
        public string? Key { get; set; }
        /// <summary> The Issuer of the Jwt Settings </summary>
        public string? Issuer { get; set; }
        /// <summary> The Audience of the Jwt Settings </summary>
        public string? Audience { get; set; }
        /// <summary> Value of The Access Token Expiry In Minutes of the Jwt Settings </summary>
        public double AccessTokenExpiryInMinutes { get; set; }
    }

    public class CreateSessionParam
    {
        /// <summary> The unique id of the User.</summary>
        public int UserId { get; set; }
        /// <summary> The Jwt Token for the User Session.</summary>
        public string? JwtToken { get; set; }
        /// <summary> The RememberMe Status of the User.</summary>
        public bool RememberMe { get; set; }
        /// <summary> The Expiry Date of the User Session.</summary>
        public DateTime ExpiryDate { get; set; }
        /// <summary> The Ip Address of the User.</summary>
        public string? IpAddress { get; set; }
        /// <summary> The UserAgent Value.</summary>
        public string? UserAgent { get; set; }
    }

}
