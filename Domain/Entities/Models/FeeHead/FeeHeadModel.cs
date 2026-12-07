using System;
using System.Collections.Generic;

namespace Entities.Models.FeeHead
{
    /// <summary>
    /// Represents the data model for FeeHead entity.
    /// </summary>
    public class FeeHeadModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Feeheadcode text value.
        /// </summary>
        public string Feeheadcode { get; set; }

        /// <summary>
        /// Gets or sets the Feeheadname text value.
        /// </summary>
        public string Feeheadname { get; set; }

        /// <summary>
        /// Gets or sets the Feecategory text value.
        /// </summary>
        public string Feecategory { get; set; }

        /// <summary>
        /// Gets or sets the Defaultamount money value.
        /// </summary>
        public decimal Defaultamount { get; set; }

        /// <summary>
        /// Gets or sets the Isrefundable boolean value.
        /// </summary>
        public bool Isrefundable { get; set; }

        /// <summary>
        /// Gets or sets the Isactive boolean value.
        /// </summary>
        public bool Isactive { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for FeeHead entity with related data and hierarchical information.
    /// </summary>
    public class FeeHeadReferenceResponse
    {

        /// <summary>
        /// Gets or sets the FeeHead identifier.
        /// </summary>
        public Int32 FeeHeadId { get; set; }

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
        /// Gets or sets the comma-separated names from FeeHead.
        /// </summary>
      public string FeeHeadNames { get; set; }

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
