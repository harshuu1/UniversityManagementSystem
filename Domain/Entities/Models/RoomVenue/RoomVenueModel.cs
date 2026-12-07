using System;
using System.Collections.Generic;

namespace Entities.Models.RoomVenue
{
    /// <summary>
    /// Represents the data model for RoomVenue entity.
    /// </summary>
    public class RoomVenueModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Roomcode text value.
        /// </summary>
        public string Roomcode { get; set; }

        /// <summary>
        /// Gets or sets the Roomname text value.
        /// </summary>
        public string Roomname { get; set; }

        /// <summary>
        /// Gets or sets the Plantid identifier from Campus.
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Gets or sets the Plantid display value from Campus.
        /// </summary>
        public string? Plantid_Campus { get; set; }

        /// <summary>
        /// Gets or sets the Venuetype text value.
        /// </summary>
        public string Venuetype { get; set; }

        /// <summary>
        /// Gets or sets the Seatingcapacity value.
        /// </summary>
        public int Seatingcapacity { get; set; }

        /// <summary>
        /// Gets or sets the Isactive boolean value.
        /// </summary>
        public bool Isactive { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for RoomVenue entity with related data and hierarchical information.
    /// </summary>
    public class RoomVenueReferenceResponse
    {

        /// <summary>
        /// Gets or sets the RoomVenue identifier.
        /// </summary>
        public Int32 RoomVenueId { get; set; }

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
        /// Gets or sets the comma-separated names from RoomVenue.
        /// </summary>
      public string RoomVenueNames { get; set; }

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
