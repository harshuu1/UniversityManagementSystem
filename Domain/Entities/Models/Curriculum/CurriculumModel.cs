using System;
using System.Collections.Generic;

namespace Entities.Models.Curriculum
{
    /// <summary>
    /// Represents the data model for Curriculum entity.
    /// </summary>
    public class CurriculumModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Curriculumcode text value.
        /// </summary>
        public string Curriculumcode { get; set; }

        /// <summary>
        /// Gets or sets the Curriculumtitle text value.
        /// </summary>
        public string Curriculumtitle { get; set; }

        /// <summary>
        /// Gets or sets the Programid identifier from AcademicProgram.
        /// </summary>
        public Int32 Programid { get; set; }

        /// <summary>
        /// Gets or sets the Programid display value from AcademicProgram.
        /// </summary>
        public string? Programid_AcademicProgram { get; set; }

        /// <summary>
        /// Gets or sets the Applicablecohortfrom text value.
        /// </summary>
        public string Applicablecohortfrom { get; set; }

        /// <summary>
        /// Gets or sets the Versionnumber text value.
        /// </summary>
        public string Versionnumber { get; set; }

        /// <summary>
        /// Gets or sets the Effectivefromdate date/time value.
        /// </summary>
        public DateOnly Effectivefromdate { get; set; }

        /// <summary>
        /// Gets or sets the Syllabusoverview rich text content / color value.
        /// </summary>
        public string? Syllabusoverview { get; set; }

        /// <summary>
        /// Gets or sets the Isapprovedbybos boolean value.
        /// </summary>
        public bool Isapprovedbybos { get; set; }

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
    /// Represents the reference response model for Curriculum entity with related data and hierarchical information.
    /// </summary>
    public class CurriculumReferenceResponse
    {

        /// <summary>
        /// Gets or sets the Curriculum identifier.
        /// </summary>
        public Int32 CurriculumId { get; set; }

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
        /// Gets or sets the comma-separated names from Curriculum.
        /// </summary>
      public string CurriculumNames { get; set; }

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
