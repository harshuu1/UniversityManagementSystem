using System;
using System.Collections.Generic;

namespace Entities.Models.CurriculumSubject
{
    /// <summary>
    /// Represents the data model for CurriculumSubject entity.
    /// </summary>
    public class CurriculumSubjectModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Mappingcode text value.
        /// </summary>
        public string Mappingcode { get; set; }

        /// <summary>
        /// Gets or sets the Subjectid identifier from AcademicSubject.
        /// </summary>
        public Int32 Subjectid { get; set; }

        /// <summary>
        /// Gets or sets the Subjectid display value from AcademicSubject.
        /// </summary>
        public string? Subjectid_AcademicSubject { get; set; }

        /// <summary>
        /// Gets or sets the Semesternumber value.
        /// </summary>
        public int Semesternumber { get; set; }

        /// <summary>
        /// Gets or sets the Creditsassigned decimal value.
        /// </summary>
        public decimal Creditsassigned { get; set; }

        /// <summary>
        /// Gets or sets the Ismandatorycore boolean value.
        /// </summary>
        public bool Ismandatorycore { get; set; }

        /// <summary>
        /// Gets or sets the Prerequisitecode text value.
        /// </summary>
        public string? Prerequisitecode { get; set; }

        /// <summary>
        /// Gets or sets the foreign key reference to Curriculum.
        /// </summary>
        public Int32 CurriculumId { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for CurriculumSubject entity with related data and hierarchical information.
    /// </summary>
    public class CurriculumSubjectReferenceResponse
    {

        /// <summary>
        /// Gets or sets the CurriculumSubject identifier.
        /// </summary>
        public Int32 CurriculumSubjectId { get; set; }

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
        /// Gets or sets the comma-separated names from CurriculumSubject.
        /// </summary>
      public string CurriculumSubjectNames { get; set; }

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
