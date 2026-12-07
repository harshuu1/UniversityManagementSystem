using System;
using System.Collections.Generic;

namespace Entities.Models.AlumniProfile
{
    /// <summary>
    /// Represents the data model for AlumniProfile entity.
    /// </summary>
    public class AlumniProfileModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Alumnicode text value.
        /// </summary>
        public string Alumnicode { get; set; }

        /// <summary>
        /// Gets or sets the Fullname text value.
        /// </summary>
        public string Fullname { get; set; }

        /// <summary>
        /// Gets or sets the Programid identifier from AcademicProgram.
        /// </summary>
        public Int32 Programid { get; set; }

        /// <summary>
        /// Gets or sets the Programid display value from AcademicProgram.
        /// </summary>
        public string? Programid_AcademicProgram { get; set; }

        /// <summary>
        /// Gets or sets the Graduationyear value.
        /// </summary>
        public int Graduationyear { get; set; }

        /// <summary>
        /// Gets or sets the Currentorganization text value.
        /// </summary>
        public string? Currentorganization { get; set; }

        /// <summary>
        /// Gets or sets the Ismentoravailable boolean value.
        /// </summary>
        public bool Ismentoravailable { get; set; }

        /// <summary>
        /// Gets or sets the Donationpledged money value.
        /// </summary>
        public decimal? Donationpledged { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for AlumniProfile entity with related data and hierarchical information.
    /// </summary>
    public class AlumniProfileReferenceResponse
    {

        /// <summary>
        /// Gets or sets the AlumniProfile identifier.
        /// </summary>
        public Int32 AlumniProfileId { get; set; }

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
        /// Gets or sets the comma-separated names from AlumniProfile.
        /// </summary>
      public string AlumniProfileNames { get; set; }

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
