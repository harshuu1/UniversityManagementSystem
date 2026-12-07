using System;
using System.Collections.Generic;

namespace Entities.Models.ResearchProject
{
    /// <summary>
    /// Represents the data model for ResearchProject entity.
    /// </summary>
    public class ResearchProjectModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Grantcode text value.
        /// </summary>
        public string Grantcode { get; set; }

        /// <summary>
        /// Gets or sets the Projecttitle text value.
        /// </summary>
        public string Projecttitle { get; set; }

        /// <summary>
        /// Gets or sets the Plantid identifier from Campus.
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Gets or sets the Plantid display value from Campus.
        /// </summary>
        public string? Plantid_Campus { get; set; }

        /// <summary>
        /// Gets or sets the Principalinvestigatorid identifier from FacultyMember.
        /// </summary>
        public Int32 Principalinvestigatorid { get; set; }

        /// <summary>
        /// Gets or sets the Principalinvestigatorid display value from FacultyMember.
        /// </summary>
        public string? Principalinvestigatorid_FacultyMember { get; set; }

        /// <summary>
        /// Gets or sets the Fundingagency text value.
        /// </summary>
        public string Fundingagency { get; set; }

        /// <summary>
        /// Gets or sets the Sanctionedgrant money value.
        /// </summary>
        public decimal Sanctionedgrant { get; set; }

        /// <summary>
        /// Gets or sets the Ethicscleared boolean value.
        /// </summary>
        public bool Ethicscleared { get; set; }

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
    /// Represents the reference response model for ResearchProject entity with related data and hierarchical information.
    /// </summary>
    public class ResearchProjectReferenceResponse
    {

        /// <summary>
        /// Gets or sets the ResearchProject identifier.
        /// </summary>
        public Int32 ResearchProjectId { get; set; }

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
        /// Gets or sets the comma-separated names from ResearchProject.
        /// </summary>
      public string ResearchProjectNames { get; set; }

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
