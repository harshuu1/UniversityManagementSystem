using System.ComponentModel.DataAnnotations;

namespace DTOs.FormPermission
{
    public class FormPermissionDto
    {
        /// <summary>
        /// The unique identifier of the form permission.
        /// Null for create (POST), required for update (PUT).
        /// </summary>
        public int? ID { get; set; }

        /// <summary>
        /// The unique identifier of the form.
        /// </summary>
        [Required(ErrorMessage = "Form is required")]
        public int FormId { get; set; }

        /// <summary>
        /// The display name of the form.
        /// </summary>
        public string? FormName { get; set; }

        /// <summary>
        /// Indicates whether edit permission is granted for the form.
        /// </summary>
        public bool IsEdit { get; set; }

        /// <summary>
        /// Indicates whether delete permission is granted for the form.
        /// </summary>
        public bool IsDelete { get; set; }

        /// <summary>
        /// Indicates whether view permission is granted for the form.
        /// </summary>
        public bool IsView { get; set; }

        /// <summary>
        /// The unique identifier of the role to which the form permissions apply.
        /// </summary>
        public int RoleId { get; set; }
    }
}
