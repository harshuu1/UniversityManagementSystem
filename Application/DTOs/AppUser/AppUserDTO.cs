using System.ComponentModel.DataAnnotations;

namespace DTOs.AppUser;

public class AppUserDTO
{
    /// <summary> The unique id of the User.</summary>
    public int ID { get; set; }

    /// <summary> The First Name of the User </summary>
    [Required(ErrorMessage = "First name is required")]
    public required string FirstName { get; set; }

    /// <summary> The Last Name of the User </summary>
    [Required(ErrorMessage = "Last name is required")]
    public required string LastName { get; set; }

    /// <summary> The Phone No of the User </summary>
    [Required(ErrorMessage = "Phone number is required")]
    public required string PhoneNo { get; set; }

    /// <summary> The Email of the User </summary>
    [Required(ErrorMessage = "Email is required")]
    public required string Email { get; set; }

    /// <summary> The Password of the User </summary>
    public string? Password { get; set; }

    /// <summary> The RoleId of the User </summary>
    [Required(ErrorMessage = "RoleId is required")]
    public required int RoleId { get; set; }

    /// <summary> The Last Password Changed Date</summary>
    public DateTime? LastPasswordChanged { get; set; }

    /// <summary> The Administrator status the User </summary>
    public bool IsAdministrator { get; set; }

    /// <summary> The Active Status of the User </summary>
    public bool IsActive { get; set; }

    /// <summary> The Login Status of the User </summary>
    public string? LoginStatus { get; set; }

    /// <summary> IsFirstPasswordChange </summary>
    public bool? IsFirstPasswordChange { get; set; }

    /// <summary> IsPasswordExpired </summary>
    public bool? IsPasswordExpired { get; set; }

    /// <summary> IsAutoPassword </summary>
    public bool IsAutoPassword { get; set; }

}