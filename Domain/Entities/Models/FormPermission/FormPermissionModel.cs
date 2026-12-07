namespace Entities.Models.FormPermission
{
    public class FormPermissionModel : CommonFields
    {
        /// <summary>The unique identifier for the form permission record.</summary>
        public int ID { get; set; }
        /// <summary>The unique identifier of the form associated with this permission.</summary>
        public int? FormId { get; set; }
        /// <summary>The name of the form associated with this permission.</summary>
        public string? FormName { get; set; }
        /// <summary>Indicates whether the assigned role(s) have edit permissions on the form.</summary>
        public bool IsEdit { get; set; }     // Match @CanEdit
        /// <summary>Indicates whether the assigned role(s) have delete permissions on the form.</summary>
        public bool IsDelete { get; set; }   // Match @CanDelete
        /// <summary>Indicates whether the assigned role(s) have view permissions on the form.</summary>
        public bool IsView { get; set; }     // Match @CanView
        /// <summary>The unique identifier of the role assigned to this form permission.</summary>
        public int? RoleId { get; set; }
        /// <summary>The unique identifier of the parent form, used for hierarchical form relationships.</summary>
        public int? ParentFormId { get; set; }
        /// <summary>A collection of role identifiers to which this form permission applies.</summary>
        public List<int>? RoleIds { get; set; }
        /// <summary>A collection of form identifiers to which this permission configuration applies.</summary>
        public List<int>? FormIds { get; set; }
    }
}

