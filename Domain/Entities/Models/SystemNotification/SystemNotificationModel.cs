using System;
using System.Collections.Generic;

namespace Entities.Models.SystemNotification
{
    /// <summary>
    /// Represents the data model for SystemNotification entity.
    /// </summary>
    public class SystemNotificationModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Noticecode text value.
        /// </summary>
        public string Noticecode { get; set; }

        /// <summary>
        /// Gets or sets the Title text value.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the Message text value.
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets the Noticecategory text value.
        /// </summary>
        public string Noticecategory { get; set; }

        /// <summary>
        /// Gets or sets the Deliverychannel text value.
        /// </summary>
        public string Deliverychannel { get; set; }

        /// <summary>
        /// Gets or sets the Targetcampuses values from Campus.
        /// </summary>
        public string? Targetcampuses_Campus { get; set; }
        /// <summary>
        /// Gets or sets the comma-separated IDs for Targetcampuses from Campus.
        /// </summary>
        public string? Targetcampuses_CampusIds { get; set; }

        /// <summary>
        /// Gets or sets the Targetaudience text value.
        /// </summary>
        public string? Targetaudience { get; set; }

        /// <summary>
        /// Gets or sets the Noticecolor rich text content / color value.
        /// </summary>
        public string? Noticecolor { get; set; }

        /// <summary>
        /// Gets or sets the Sentat date/time value.
        /// </summary>
        public DateTime? Sentat { get; set; }

        /// <summary>
        /// Gets or sets the Isurgent boolean value.
        /// </summary>
        public bool Isurgent { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for SystemNotification entity with related data and hierarchical information.
    /// </summary>
    public class SystemNotificationReferenceResponse
    {

        /// <summary>
        /// Gets or sets the SystemNotification identifier.
        /// </summary>
        public Int32 SystemNotificationId { get; set; }

        /// <summary>
        /// Gets or sets the parent identifier for hierarchical relationships.
        /// </summary>
       public Int32 ParentIdColumn { get; set; }

        /// <summary>
        /// Gets or sets the list of document names associated with this entity.
        /// </summary>
       public List<string> DocumentName { get; set; } = new();

        /// <summary>
        /// Gets or sets a value indicating whether this is a parent table.
        /// </summary>
       public bool IsParentTable { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this entity has child references.
        /// </summary>
       public bool HasChildReferences { get; set; }

        /// <summary>
        /// Gets or sets the list of child table names.
        /// </summary>
       public List<string> ChildTableNames { get; set; } = new();

        /// <summary>
        /// Gets or sets the comma-separated names from .
        /// </summary>
      public string Names { get; set; }

        /// <summary>
        /// Gets or sets the comma-separated names from SystemNotification.
        /// </summary>
      public string SystemNotificationNames { get; set; }

        /// <summary>
        /// Gets or sets the dictionary mapping table names to their associated name lists.
        /// </summary>
       public Dictionary<string, List<string>> NamesByTable { get; set; } = new();

        /// <summary>
        /// Gets or sets the dictionary mapping table names to their additional item counts.
        /// </summary>
       public Dictionary<string, int> MoreCountByTable { get; set; } = new();
        /// <summary>
        /// Gets or sets the dictionary that maps each related table name to the list of parent field names
        /// </summary>
       public Dictionary<string, List<string>> ParentFieldByTable { get; set; } = new();
        /// <summary>
        /// Gets or sets the dictionary that maps each related table name to the display column name
        /// </summary>
       public Dictionary<string, string> DisplayColumnByTable { get; set; }
    }
}
