using System;
using System.Collections.Generic;

namespace Entities.Models.University
{
    /// <summary>
    /// Represents the data model for University entity.
    /// </summary>
    public class UniversityModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Universitycode text value.
        /// </summary>
        public string Universitycode { get; set; }

        /// <summary>
        /// Gets or sets the Universityname text value.
        /// </summary>
        public string Universityname { get; set; }

        /// <summary>
        /// Gets or sets the Universitytype text value.
        /// </summary>
        public string Universitytype { get; set; }

        /// <summary>
        /// Gets or sets the Establishedyear value.
        /// </summary>
        public int? Establishedyear { get; set; }

        /// <summary>
        /// Gets or sets the Brandcolor rich text content / color value.
        /// </summary>
        public string? Brandcolor { get; set; }

        /// <summary>
        /// Gets or sets the Universitylogo image as Base64 encoded string.
        /// </summary>
        public string? UniversitylogoImageBase64 { get; set; }

        /// <summary>
        /// Gets or sets the Universitylogo image as byte array.
        /// </summary>
        public byte[]? Universitylogo { get; set; }

        /// <summary>
        /// Gets or sets the Chancellorname text value.
        /// </summary>
        public string? Chancellorname { get; set; }

        /// <summary>
        /// Gets or sets the Vicechancellorname text value.
        /// </summary>
        public string? Vicechancellorname { get; set; }

        /// <summary>
        /// Gets or sets the Ugcaccreditationid text value.
        /// </summary>
        public string? Ugcaccreditationid { get; set; }

        /// <summary>
        /// Gets or sets the Officialemail text value.
        /// </summary>
        public string Officialemail { get; set; }

        /// <summary>
        /// Gets or sets the Website value.
        /// </summary>
        public string? Website { get; set; }
        /// <summary>
        /// Gets or sets the Website values from .
        /// </summary>
        public string? Website_ { get; set; }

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
    /// Represents the reference response model for University entity with related data and hierarchical information.
    /// </summary>
    public class UniversityReferenceResponse
    {

        /// <summary>
        /// Gets or sets the University identifier.
        /// </summary>
        public Int32 UniversityId { get; set; }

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
        /// Gets or sets the comma-separated names from University.
        /// </summary>
      public string UniversityNames { get; set; }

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
