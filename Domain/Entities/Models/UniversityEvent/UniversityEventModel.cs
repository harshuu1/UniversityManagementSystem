using System;
using System.Collections.Generic;

namespace Entities.Models.UniversityEvent
{
    /// <summary>
    /// Represents the data model for UniversityEvent entity.
    /// </summary>
    public class UniversityEventModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Eventcode text value.
        /// </summary>
        public string Eventcode { get; set; }

        /// <summary>
        /// Gets or sets the Eventtitle text value.
        /// </summary>
        public string Eventtitle { get; set; }

        /// <summary>
        /// Gets or sets the Plantid identifier from Campus.
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Gets or sets the Plantid display value from Campus.
        /// </summary>
        public string? Plantid_Campus { get; set; }

        /// <summary>
        /// Gets or sets the Eventcategory text value.
        /// </summary>
        public string Eventcategory { get; set; }

        /// <summary>
        /// Gets or sets the Eventdate date/time value.
        /// </summary>
        public DateTime Eventdate { get; set; }

        /// <summary>
        /// Gets or sets the Eventduration date/time value.
        /// </summary>
        public TimeSpan? Eventduration { get; set; }

        /// <summary>
        /// Gets or sets the Venueid identifier from RoomVenue.
        /// </summary>
        public Int32? Venueid { get; set; }

        /// <summary>
        /// Gets or sets the Venueid display value from RoomVenue.
        /// </summary>
        public string? Venueid_RoomVenue { get; set; }

        /// <summary>
        /// Gets or sets the Eventstatus text value.
        /// </summary>
        public string Eventstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for UniversityEvent entity with related data and hierarchical information.
    /// </summary>
    public class UniversityEventReferenceResponse
    {

        /// <summary>
        /// Gets or sets the UniversityEvent identifier.
        /// </summary>
        public Int32 UniversityEventId { get; set; }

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
        /// Gets or sets the comma-separated names from UniversityEvent.
        /// </summary>
      public string UniversityEventNames { get; set; }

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
