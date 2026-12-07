using System;
using System.Collections.Generic;

namespace Entities.Models.Campus
{
    /// <summary>
    /// Represents the data model for Campus entity.
    /// </summary>
    public class CampusModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Campuscode text value.
        /// </summary>
        public string Campuscode { get; set; }

        /// <summary>
        /// Gets or sets the Campusname text value.
        /// </summary>
        public string Campusname { get; set; }

        /// <summary>
        /// Gets or sets the Universityid identifier from University.
        /// </summary>
        public Int32 Universityid { get; set; }

        /// <summary>
        /// Gets or sets the Universityid display value from University.
        /// </summary>
        public string? Universityid_University { get; set; }

        /// <summary>
        /// Gets or sets the Campusdirector text value.
        /// </summary>
        public string? Campusdirector { get; set; }

        /// <summary>
        /// Gets or sets the City text value.
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// Gets or sets the State text value.
        /// </summary>
        public string State { get; set; }

        /// <summary>
        /// Gets or sets the Address text value.
        /// </summary>
        public string? Address { get; set; }

        /// <summary>
        /// Gets or sets the Themecolor rich text content / color value.
        /// </summary>
        public string? Themecolor { get; set; }

        /// <summary>
        /// Gets or sets the Ismaincampus boolean value.
        /// </summary>
        public bool Ismaincampus { get; set; }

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
    /// Represents the reference response model for Campus entity with related data and hierarchical information.
    /// </summary>
    public class CampusReferenceResponse
    {

        /// <summary>
        /// Gets or sets the Campus identifier.
        /// </summary>
        public Int32 CampusId { get; set; }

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
        /// Gets or sets the comma-separated names from Campus.
        /// </summary>
      public string CampusNames { get; set; }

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
