namespace Entities.Models.RedirectPermission
{
    public class RedirectPermissionModel
    {
        /// <summary> Indicates whether the user has permission to access the route.</summary>
        public bool? IsPermission { get; set; }

        /// <summary> The form path or URL to redirect the user.</summary>
        public string? FormPath { get; set; }
    }
}
