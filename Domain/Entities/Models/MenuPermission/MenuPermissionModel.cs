namespace Entities.Models.MenuPermission
{
    public class MenuPermissionModel:CommonFields
    {
        /// <summary> The unique id of the MenuPermission.</summary>
        public int Id { get; set; }

        /// <summary> The unique PermissionRoleId of the MenuPermission.</summary>
        public int PermissionRoleId { get; set; }

        /// <summary> The unique PermissionRoleName of the MenuPermission.</summary>
        public string? PermissionRoleName { get; set; }

        /// <summary> The MenuId of the MenuPermission.</summary>
        public int MenuId { get; set; }

        /// <summary> The MenuName of the MenuPermission.</summary>
        public string? MenuName { get; set; }

        /// <summary> The MenuIds of the MenuPermission.</summary>
        public List<int> MenuIds { get; set; } = new List<int>();
    }
}
