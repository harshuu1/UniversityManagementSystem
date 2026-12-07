namespace DTOs.MenuPermission
{
    public class UpdateMenuPermissionDto
    {
        /// <summary> The unique PermissionRoleId of the MenuPermission.</summary>
        public int PermissionRoleId { get; set; }

        /// <summary> The MenuName of the MenuPermission.</summary>
        public string? MenuName { get; set; }

        /// <summary> The MenuId of the MenuPermission.</summary>
        public List<int> MenuIds { get; set; } = new List<int>();
      
    }
}
