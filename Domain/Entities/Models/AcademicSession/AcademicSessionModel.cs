using System;
using System.Collections.Generic;

namespace Entities.Models.AcademicSession
{
    /// <summary>
    /// Represents the data model for AcademicSession entity.
    /// </summary>
    public class AcademicSessionModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Sessioncode text value.
        /// </summary>
        public string Sessioncode { get; set; }

        /// <summary>
        /// Gets or sets the Sessionname text value.
        /// </summary>
        public string Sessionname { get; set; }

        /// <summary>
        /// Gets or sets the Universityid identifier from University.
        /// </summary>
        public Int32 Universityid { get; set; }

        /// <summary>
        /// Gets or sets the Universityid display value from University.
        /// </summary>
        public string? Universityid_University { get; set; }

        /// <summary>
        /// Gets or sets the Startdate date/time value.
        /// </summary>
        public DateOnly Startdate { get; set; }

        /// <summary>
        /// Gets or sets the Enddate date/time value.
        /// </summary>
        public DateOnly Enddate { get; set; }

        /// <summary>
        /// Gets or sets the Iscurrentsession boolean value.
        /// </summary>
        public bool Iscurrentsession { get; set; }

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
    /// Represents the reference response model for AcademicSession entity with related data and hierarchical information.
    /// </summary>
    public class AcademicSessionReferenceResponse
    {

        /// <summary>
        /// Gets or sets the AcademicSession identifier.
        /// </summary>
        public Int32 AcademicSessionId { get; set; }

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
        /// Gets or sets the comma-separated names from AcademicSession.
        /// </summary>
      public string AcademicSessionNames { get; set; }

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
