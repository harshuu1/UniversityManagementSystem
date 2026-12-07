using System;
using System.Collections.Generic;

namespace Entities.Models.StudentAcademicHistory
{
    /// <summary>
    /// Represents the data model for StudentAcademicHistory entity.
    /// </summary>
    public class StudentAcademicHistoryModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Historycode text value.
        /// </summary>
        public string Historycode { get; set; }

        /// <summary>
        /// Gets or sets the Studentid identifier from StudentProfile.
        /// </summary>
        public Int32 Studentid { get; set; }

        /// <summary>
        /// Gets or sets the Studentid display value from StudentProfile.
        /// </summary>
        public string? Studentid_StudentProfile { get; set; }

        /// <summary>
        /// Gets or sets the Academicsessionid identifier from AcademicSession.
        /// </summary>
        public Int32 Academicsessionid { get; set; }

        /// <summary>
        /// Gets or sets the Academicsessionid display value from AcademicSession.
        /// </summary>
        public string? Academicsessionid_AcademicSession { get; set; }

        /// <summary>
        /// Gets or sets the Semesternumber value.
        /// </summary>
        public int Semesternumber { get; set; }

        /// <summary>
        /// Gets or sets the Creditsregistered decimal value.
        /// </summary>
        public decimal Creditsregistered { get; set; }

        /// <summary>
        /// Gets or sets the Creditsearned decimal value.
        /// </summary>
        public decimal Creditsearned { get; set; }

        /// <summary>
        /// Gets or sets the Semestersgpa decimal value.
        /// </summary>
        public decimal Semestersgpa { get; set; }

        /// <summary>
        /// Gets or sets the Cumulativecgpa decimal value.
        /// </summary>
        public decimal Cumulativecgpa { get; set; }

        /// <summary>
        /// Gets or sets the Promotionstatus text value.
        /// </summary>
        public string Promotionstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for StudentAcademicHistory entity with related data and hierarchical information.
    /// </summary>
    public class StudentAcademicHistoryReferenceResponse
    {

        /// <summary>
        /// Gets or sets the StudentAcademicHistory identifier.
        /// </summary>
        public Int32 StudentAcademicHistoryId { get; set; }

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
        /// Gets or sets the comma-separated names from StudentAcademicHistory.
        /// </summary>
      public string StudentAcademicHistoryNames { get; set; }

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
