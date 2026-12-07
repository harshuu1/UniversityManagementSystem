using System;
using System.Collections.Generic;

namespace Entities.Models.ExamResultRecord
{
    /// <summary>
    /// Represents the data model for ExamResultRecord entity.
    /// </summary>
    public class ExamResultRecordModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Resultrefno text value.
        /// </summary>
        public string Resultrefno { get; set; }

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
        /// Gets or sets the Semesternumber value.
        /// </summary>
        public int Semesternumber { get; set; }

        /// <summary>
        /// Gets or sets the Totalcredits decimal value.
        /// </summary>
        public decimal Totalcredits { get; set; }

        /// <summary>
        /// Gets or sets the Semestersgpa decimal value.
        /// </summary>
        public decimal Semestersgpa { get; set; }

        /// <summary>
        /// Gets or sets the Cumulativecgpa decimal value.
        /// </summary>
        public decimal Cumulativecgpa { get; set; }

        /// <summary>
        /// Gets or sets the Backlogcount value.
        /// </summary>
        public int? Backlogcount { get; set; }

        /// <summary>
        /// Gets or sets the Resultoutcome text value.
        /// </summary>
        public string Resultoutcome { get; set; }

        /// <summary>
        /// Gets or sets the Workflowstatus text value.
        /// </summary>
        public string Workflowstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for ExamResultRecord entity with related data and hierarchical information.
    /// </summary>
    public class ExamResultRecordReferenceResponse
    {

        /// <summary>
        /// Gets or sets the ExamResultRecord identifier.
        /// </summary>
        public Int32 ExamResultRecordId { get; set; }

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
        /// Gets or sets the comma-separated names from ExamResultRecord.
        /// </summary>
      public string ExamResultRecordNames { get; set; }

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
