using System;
using System.Collections.Generic;

namespace Entities.Models.IqacEvidence
{
    /// <summary>
    /// Represents the data model for IqacEvidence entity.
    /// </summary>
    public class IqacEvidenceModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Evidencecode text value.
        /// </summary>
        public string Evidencecode { get; set; }

        /// <summary>
        /// Gets or sets the Plantid identifier from Campus.
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Gets or sets the Plantid display value from Campus.
        /// </summary>
        public string? Plantid_Campus { get; set; }

        /// <summary>
        /// Gets or sets the Departmentid identifier from Department.
        /// </summary>
        public Int32 Departmentid { get; set; }

        /// <summary>
        /// Gets or sets the Departmentid display value from Department.
        /// </summary>
        public string? Departmentid_Department { get; set; }

        /// <summary>
        /// Gets or sets the Criterionid identifier from IqacCriterion.
        /// </summary>
        public Int32 Criterionid { get; set; }

        /// <summary>
        /// Gets or sets the Criterionid display value from IqacCriterion.
        /// </summary>
        public string? Criterionid_IqacCriterion { get; set; }

        /// <summary>
        /// Gets or sets the Academicsessionid identifier from AcademicSession.
        /// </summary>
        public Int32 Academicsessionid { get; set; }

        /// <summary>
        /// Gets or sets the Academicsessionid display value from AcademicSession.
        /// </summary>
        public string? Academicsessionid_AcademicSession { get; set; }

        /// <summary>
        /// Gets or sets the Achievedmetricvalue decimal value.
        /// </summary>
        public decimal Achievedmetricvalue { get; set; }

        /// <summary>
        /// Gets or sets the Complianceprogress slider value.
        /// </summary>
        public float? Complianceprogress { get; set; }

        /// <summary>
        /// Gets or sets the Verificationstatus text value.
        /// </summary>
        public string Verificationstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for IqacEvidence entity with related data and hierarchical information.
    /// </summary>
    public class IqacEvidenceReferenceResponse
    {

        /// <summary>
        /// Gets or sets the IqacEvidence identifier.
        /// </summary>
        public Int32 IqacEvidenceId { get; set; }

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
        /// Gets or sets the comma-separated names from IqacEvidence.
        /// </summary>
      public string IqacEvidenceNames { get; set; }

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
