namespace Entities.Models.Role
{
    public class RoleModel : CommonFields
    {
        /// <summary> The unique identifier of the Role.</summary>
        public int ID { get; set; }
        /// <summary> The name of the Role.</summary>
        public string? Name { get; set; }
        /// <summary>A short description or purpose of the Role. </summary>
        public string? Description { get; set; }
        /// <summary> The identifier of the associated Dashboard Profile. </summary>
        public int? DashboardProfileId { get; set; }
        /// <summary>The name of the associated Dashboard Profile. </summary>
        public string? DashboardProfileName { get; set; }
        /// <summary>Indicates whether this Role has Administrator privileges. </summary>
        public bool IsAdministrator { get; set; }
    }
    public class RelatedRoleDataDto
    {
        /// <summary>List of users associated with the Role. </summary>
        public List<RoleLinkDto> Users { get; set; } = [];
        /// <summary> List of form permissions assigned to the Role.</summary>
        public List<RoleLinkDto> FormPermissions { get; set; } = [];
        /// <summary>List of dashboard profiles linked with the Role. </summary>
        public List<RoleLinkDto> DashboardProfiles { get; set; } = [];
        /// <summary>List of menu permissions granted to the Role. </summary>
        public List<RoleLinkDto> MenuPermissions { get; set; } = [];
        /// <summary> List of reports accessible under the Role.</summary>
        public List<RoleLinkDto> Report { get; set; } = [];
    }
    public class RoleLinkDto
    {
        /// <summary> The display name of the linked entity.</summary>
        public string? Name { get; set; }
        /// <summary> The entity type (e.g., User, Form, Menu, Report). </summary>
        public string? Type { get; set; }
    }
}
