using System;
using System.Collections.Generic;

namespace Entities.Models.ExamMarksEntry
{
    /// <summary>
    /// Represents the data model for ExamMarksEntry entity.
    /// </summary>
    public class ExamMarksEntryModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Entrycode text value.
        /// </summary>
        public string Entrycode { get; set; }

        /// <summary>
        /// Gets or sets the Examsessionid identifier from ExamSession.
        /// </summary>
        public Int32 Examsessionid { get; set; }

        /// <summary>
        /// Gets or sets the Examsessionid display value from ExamSession.
        /// </summary>
        public string? Examsessionid_ExamSession { get; set; }

        /// <summary>
        /// Gets or sets the Studentid identifier from StudentProfile.
        /// </summary>
        public Int32 Studentid { get; set; }

        /// <summary>
        /// Gets or sets the Studentid display value from StudentProfile.
        /// </summary>
        public string? Studentid_StudentProfile { get; set; }

        /// <summary>
        /// Gets or sets the Subjectid identifier from AcademicSubject.
        /// </summary>
        public Int32 Subjectid { get; set; }

        /// <summary>
        /// Gets or sets the Subjectid display value from AcademicSubject.
        /// </summary>
        public string? Subjectid_AcademicSubject { get; set; }

        /// <summary>
        /// Gets or sets the Internalmarks decimal value.
        /// </summary>
        public decimal Internalmarks { get; set; }

        /// <summary>
        /// Gets or sets the Practicalmarks decimal value.
        /// </summary>
        public decimal Practicalmarks { get; set; }

        /// <summary>
        /// Gets or sets the Externalmarks decimal value.
        /// </summary>
        public decimal Externalmarks { get; set; }

        /// <summary>
        /// Gets or sets the Moderationgracemarks decimal value.
        /// </summary>
        public decimal? Moderationgracemarks { get; set; }

        /// <summary>
        /// Gets or sets the Totalmarks decimal value.
        /// </summary>
        public decimal? Totalmarks { get; set; }

        /// <summary>
        /// Gets or sets the Gradeawarded text value.
        /// </summary>
        public string? Gradeawarded { get; set; }

        /// <summary>
        /// Gets or sets the Isrevaluation boolean value.
        /// </summary>
        public bool Isrevaluation { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for ExamMarksEntry entity with related data and hierarchical information.
    /// </summary>
    public class ExamMarksEntryReferenceResponse
    {

        /// <summary>
        /// Gets or sets the ExamMarksEntry identifier.
        /// </summary>
        public Int32 ExamMarksEntryId { get; set; }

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
        /// Gets or sets the comma-separated names from ExamMarksEntry.
        /// </summary>
      public string ExamMarksEntryNames { get; set; }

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
