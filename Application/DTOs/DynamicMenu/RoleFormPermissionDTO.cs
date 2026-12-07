namespace DTOs.DynamicMenu
{
    public class RoleFormPermissionDTO
    {
        // Unique identifier of the form
        public int? FormId { get; set; }

        // Display name of the form
        public string? FormName { get; set; }

        // Indicates whether the role has permission to edit the form (@CanEdit)
        public bool IsEdit { get; set; }

        // Indicates whether the role has permission to delete the form (@CanDelete)
        public bool IsDelete { get; set; }

        // Indicates whether the role has permission to view the form (@CanView)
        public bool IsView { get; set; }

        // Role identifier to which these permissions belong
        public int? RoleId { get; set; }
    }
}
