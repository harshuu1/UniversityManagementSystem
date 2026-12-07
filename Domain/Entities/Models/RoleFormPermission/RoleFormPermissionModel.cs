namespace Entities.Models.RoleFormPermission
{
    public class RoleFormPermissionModel
    {
        /// <summary> The FormId associated with the role.</summary>
        public int? FormId { get; set; }

        /// <summary> The name of the form.</summary>
        public string? FormName { get; set; }

        /// <summary> Indicates whether edit permission is granted.</summary>
        public bool IsEdit { get; set; }     // Match @CanEdit

        /// <summary> Indicates whether delete permission is granted.</summary>
        public bool IsDelete { get; set; }   // Match @CanDelete

        /// <summary> Indicates whether view permission is granted.</summary>
        public bool IsView { get; set; }     // Match @CanView

        /// <summary> The RoleId associated with the permissions.</summary>
        public int? RoleId { get; set; }
    }
}
