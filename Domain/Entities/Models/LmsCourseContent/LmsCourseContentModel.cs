using System;
using System.Collections.Generic;

namespace Entities.Models.LmsCourseContent
{
    /// <summary>
    /// Represents the data model for LmsCourseContent entity.
    /// </summary>
    public class LmsCourseContentModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Modulecode text value.
        /// </summary>
        public string Modulecode { get; set; }

        /// <summary>
        /// Gets or sets the Contenttitle text value.
        /// </summary>
        public string Contenttitle { get; set; }

        /// <summary>
        /// Gets or sets the Subjectid identifier from AcademicSubject.
        /// </summary>
        public Int32 Subjectid { get; set; }

        /// <summary>
        /// Gets or sets the Subjectid display value from AcademicSubject.
        /// </summary>
        public string? Subjectid_AcademicSubject { get; set; }

        /// <summary>
        /// Gets or sets the Facultyid identifier from FacultyMember.
        /// </summary>
        public Int32 Facultyid { get; set; }

        /// <summary>
        /// Gets or sets the Facultyid display value from FacultyMember.
        /// </summary>
        public string? Facultyid_FacultyMember { get; set; }

        /// <summary>
        /// Gets or sets the Contenttype text value.
        /// </summary>
        public string Contenttype { get; set; }

        /// <summary>
        /// Gets or sets the Resourceurl value.
        /// </summary>
        public string? Resourceurl { get; set; }
        /// <summary>
        /// Gets or sets the Resourceurl values from .
        /// </summary>
        public string? Resourceurl_ { get; set; }

        /// <summary>
        /// Gets or sets the Maxscore decimal value.
        /// </summary>
        public decimal? Maxscore { get; set; }

        /// <summary>
        /// Gets or sets the Duedate date/time value.
        /// </summary>
        public DateOnly? Duedate { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for LmsCourseContent entity with related data and hierarchical information.
    /// </summary>
    public class LmsCourseContentReferenceResponse
    {

        /// <summary>
        /// Gets or sets the LmsCourseContent identifier.
        /// </summary>
        public Int32 LmsCourseContentId { get; set; }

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
        /// Gets or sets the comma-separated names from LmsCourseContent.
        /// </summary>
      public string LmsCourseContentNames { get; set; }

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
