namespace DTOs.Auth;

public class AuthDTO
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
    public bool IsTwoFactorRequired { get; set; }
    public string? Channel { get; set; }
}