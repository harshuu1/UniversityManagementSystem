using System.ComponentModel.DataAnnotations;

namespace DTOs.Role
{
    public class RoleDTO
    {
        /// <summary> The unique identifier of the Role.</summary>
        public int ID { get; set; }

        /// <summary> The name of the Role.</summary>
        [Required(ErrorMessage = "Role name is required")]
        public required string Name { get; set; }

        /// <summary>A short description or purpose of the Role. </summary>
        public string? Description { get; set; }

        /// <summary> The identifier of the associated Dashboard Profile. </summary>
        [Required(ErrorMessage = "DashboardProfileId is required")]
        public int DashboardProfileId { get; set; }

        /// <summary>Indicates whether this Role has Administrator privileges. </summary>
        [Required(ErrorMessage = "IsAdministrator is required")]
        public bool IsAdministrator { get; set; }
    }
}
