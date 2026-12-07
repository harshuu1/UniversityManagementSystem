using System;
using System.Collections.Generic;

namespace Entities.Models.TransportPass
{
    /// <summary>
    /// Represents the data model for TransportPass entity.
    /// </summary>
    public class TransportPassModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Passnumber text value.
        /// </summary>
        public string Passnumber { get; set; }

        /// <summary>
        /// Gets or sets the Routeid identifier from TransportRoute.
        /// </summary>
        public Int32 Routeid { get; set; }

        /// <summary>
        /// Gets or sets the Routeid display value from TransportRoute.
        /// </summary>
        public string? Routeid_TransportRoute { get; set; }

        /// <summary>
        /// Gets or sets the Studentid identifier from StudentProfile.
        /// </summary>
        public Int32 Studentid { get; set; }

        /// <summary>
        /// Gets or sets the Studentid display value from StudentProfile.
        /// </summary>
        public string? Studentid_StudentProfile { get; set; }

        /// <summary>
        /// Gets or sets the Boardingstop text value.
        /// </summary>
        public string Boardingstop { get; set; }

        /// <summary>
        /// Gets or sets the Validuntil date/time value.
        /// </summary>
        public DateOnly Validuntil { get; set; }

        /// <summary>
        /// Gets or sets the Passbarcode barcode value.
        /// </summary>
        public string? Passbarcode { get; set; }

        /// <summary>
        /// Gets or sets the Passstatus text value.
        /// </summary>
        public string Passstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for TransportPass entity with related data and hierarchical information.
    /// </summary>
    public class TransportPassReferenceResponse
    {

        /// <summary>
        /// Gets or sets the TransportPass identifier.
        /// </summary>
        public Int32 TransportPassId { get; set; }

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
        /// Gets or sets the comma-separated names from TransportPass.
        /// </summary>
      public string TransportPassNames { get; set; }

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
