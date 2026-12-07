using System;
using System.Collections.Generic;

namespace Entities.Models.AdmissionSession
{
    /// <summary>
    /// Represents the data model for AdmissionSession entity.
    /// </summary>
    public class AdmissionSessionModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Sessioncode text value.
        /// </summary>
        public string Sessioncode { get; set; }

        /// <summary>
        /// Gets or sets the Title text value.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the Academicsessionid identifier from AcademicSession.
        /// </summary>
        public Int32 Academicsessionid { get; set; }

        /// <summary>
        /// Gets or sets the Academicsessionid display value from AcademicSession.
        /// </summary>
        public string? Academicsessionid_AcademicSession { get; set; }

        /// <summary>
        /// Gets or sets the Plantid identifier from Campus.
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Gets or sets the Plantid display value from Campus.
        /// </summary>
        public string? Plantid_Campus { get; set; }

        /// <summary>
        /// Gets or sets the Programid identifier from AcademicProgram.
        /// </summary>
        public Int32 Programid { get; set; }

        /// <summary>
        /// Gets or sets the Programid display value from AcademicProgram.
        /// </summary>
        public string? Programid_AcademicProgram { get; set; }

        /// <summary>
        /// Gets or sets the Approvedintakeseats value.
        /// </summary>
        public int Approvedintakeseats { get; set; }

        /// <summary>
        /// Gets or sets the Mineligibilitypercent decimal value.
        /// </summary>
        public decimal Mineligibilitypercent { get; set; }

        /// <summary>
        /// Gets or sets the Applicationstartdate date/time value.
        /// </summary>
        public DateOnly Applicationstartdate { get; set; }

        /// <summary>
        /// Gets or sets the Applicationenddate date/time value.
        /// </summary>
        public DateOnly Applicationenddate { get; set; }

        /// <summary>
        /// Gets or sets the Applicationfee money value.
        /// </summary>
        public decimal Applicationfee { get; set; }

        /// <summary>
        /// Gets or sets the Sessionstatus text value.
        /// </summary>
        public string Sessionstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for AdmissionSession entity with related data and hierarchical information.
    /// </summary>
    public class AdmissionSessionReferenceResponse
    {

        /// <summary>
        /// Gets or sets the AdmissionSession identifier.
        /// </summary>
        public Int32 AdmissionSessionId { get; set; }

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
        /// Gets or sets the comma-separated names from AdmissionSession.
        /// </summary>
      public string AdmissionSessionNames { get; set; }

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
