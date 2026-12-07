using System;
using System.Collections.Generic;

namespace Entities.Models.ScholarshipAward
{
    /// <summary>
    /// Represents the data model for ScholarshipAward entity.
    /// </summary>
    public class ScholarshipAwardModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Awardcode text value.
        /// </summary>
        public string Awardcode { get; set; }

        /// <summary>
        /// Gets or sets the Studentid identifier from StudentProfile.
        /// </summary>
        public Int32 Studentid { get; set; }

        /// <summary>
        /// Gets or sets the Studentid display value from StudentProfile.
        /// </summary>
        public string? Studentid_StudentProfile { get; set; }

        /// <summary>
        /// Gets or sets the Schemeid identifier from ScholarshipScheme.
        /// </summary>
        public Int32 Schemeid { get; set; }

        /// <summary>
        /// Gets or sets the Schemeid display value from ScholarshipScheme.
        /// </summary>
        public string? Schemeid_ScholarshipScheme { get; set; }

        /// <summary>
        /// Gets or sets the Academicsessionid identifier from AcademicSession.
        /// </summary>
        public Int32 Academicsessionid { get; set; }

        /// <summary>
        /// Gets or sets the Academicsessionid display value from AcademicSession.
        /// </summary>
        public string? Academicsessionid_AcademicSession { get; set; }

        /// <summary>
        /// Gets or sets the Awardamount money value.
        /// </summary>
        public decimal Awardamount { get; set; }

        /// <summary>
        /// Gets or sets the Approvalstatus text value.
        /// </summary>
        public string Approvalstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for ScholarshipAward entity with related data and hierarchical information.
    /// </summary>
    public class ScholarshipAwardReferenceResponse
    {

        /// <summary>
        /// Gets or sets the ScholarshipAward identifier.
        /// </summary>
        public Int32 ScholarshipAwardId { get; set; }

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
        /// Gets or sets the comma-separated names from ScholarshipAward.
        /// </summary>
      public string ScholarshipAwardNames { get; set; }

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
