
namespace DTOs.MenuPermission
{
    public class MenuPermissionDto
    {

        /// <summary> The unique id of the MenuPermission.</summary>
        public int Id { get; set; }

        /// <summary> The unique PermissionRoleId of the MenuPermission.</summary>
        public int PermissionRoleId { get; set; }

        /// <summary> The MenuId of the MenuPermission.</summary>
        public int MenuId { get; set; }
       
    }
}
