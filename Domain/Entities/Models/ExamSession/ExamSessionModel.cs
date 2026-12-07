using System;
using System.Collections.Generic;

namespace Entities.Models.ExamSession
{
    /// <summary>
    /// Represents the data model for ExamSession entity.
    /// </summary>
    public class ExamSessionModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Examsessioncode text value.
        /// </summary>
        public string Examsessioncode { get; set; }

        /// <summary>
        /// Gets or sets the Examtitle text value.
        /// </summary>
        public string Examtitle { get; set; }

        /// <summary>
        /// Gets or sets the Academicsessionid identifier from AcademicSession.
        /// </summary>
        public Int32 Academicsessionid { get; set; }

        /// <summary>
        /// Gets or sets the Academicsessionid display value from AcademicSession.
        /// </summary>
        public string? Academicsessionid_AcademicSession { get; set; }

        /// <summary>
        /// Gets or sets the Examtype text value.
        /// </summary>
        public string Examtype { get; set; }

        /// <summary>
        /// Gets or sets the Startdate date/time value.
        /// </summary>
        public DateOnly Startdate { get; set; }

        /// <summary>
        /// Gets or sets the Enddate date/time value.
        /// </summary>
        public DateOnly Enddate { get; set; }

        /// <summary>
        /// Gets or sets the Examstarttime date/time value.
        /// </summary>
        public TimeSpan? Examstarttime { get; set; }

        /// <summary>
        /// Gets or sets the Examduration date/time value.
        /// </summary>
        public TimeSpan? Examduration { get; set; }

        /// <summary>
        /// Gets or sets the Examstatus text value.
        /// </summary>
        public string Examstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for ExamSession entity with related data and hierarchical information.
    /// </summary>
    public class ExamSessionReferenceResponse
    {

        /// <summary>
        /// Gets or sets the ExamSession identifier.
        /// </summary>
        public Int32 ExamSessionId { get; set; }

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
        /// Gets or sets the comma-separated names from ExamSession.
        /// </summary>
      public string ExamSessionNames { get; set; }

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
