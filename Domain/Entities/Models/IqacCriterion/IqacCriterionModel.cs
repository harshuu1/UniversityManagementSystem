using System;
using System.Collections.Generic;

namespace Entities.Models.IqacCriterion
{
    /// <summary>
    /// Represents the data model for IqacCriterion entity.
    /// </summary>
    public class IqacCriterionModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Criterioncode text value.
        /// </summary>
        public string Criterioncode { get; set; }

        /// <summary>
        /// Gets or sets the Criteriontitle text value.
        /// </summary>
        public string Criteriontitle { get; set; }

        /// <summary>
        /// Gets or sets the Frameworkid identifier from AccreditationFramework.
        /// </summary>
        public Int32 Frameworkid { get; set; }

        /// <summary>
        /// Gets or sets the Frameworkid display value from AccreditationFramework.
        /// </summary>
        public string? Frameworkid_AccreditationFramework { get; set; }

        /// <summary>
        /// Gets or sets the Maxweightage decimal value.
        /// </summary>
        public decimal Maxweightage { get; set; }

        /// <summary>
        /// Gets or sets the Criteriontype text value.
        /// </summary>
        public string Criteriontype { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for IqacCriterion entity with related data and hierarchical information.
    /// </summary>
    public class IqacCriterionReferenceResponse
    {

        /// <summary>
        /// Gets or sets the IqacCriterion identifier.
        /// </summary>
        public Int32 IqacCriterionId { get; set; }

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
        /// Gets or sets the comma-separated names from IqacCriterion.
        /// </summary>
      public string IqacCriterionNames { get; set; }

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
