using System;
using System.Collections.Generic;

namespace Entities.Models.FeeInvoiceLine
{
    /// <summary>
    /// Represents the data model for FeeInvoiceLine entity.
    /// </summary>
    public class FeeInvoiceLineModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Linecode text value.
        /// </summary>
        public string Linecode { get; set; }

        /// <summary>
        /// Gets or sets the Feeheadid identifier from FeeHead.
        /// </summary>
        public Int32 Feeheadid { get; set; }

        /// <summary>
        /// Gets or sets the Feeheadid display value from FeeHead.
        /// </summary>
        public string? Feeheadid_FeeHead { get; set; }

        /// <summary>
        /// Gets or sets the Quantity decimal value.
        /// </summary>
        public decimal Quantity { get; set; }

        /// <summary>
        /// Gets or sets the Unitfee money value.
        /// </summary>
        public decimal Unitfee { get; set; }

        /// <summary>
        /// Gets or sets the Discountamount money value.
        /// </summary>
        public decimal? Discountamount { get; set; }

        /// <summary>
        /// Gets or sets the Linetotal money value.
        /// </summary>
        public decimal? Linetotal { get; set; }

        /// <summary>
        /// Gets or sets the foreign key reference to FeeInvoice.
        /// </summary>
        public Int32 FeeInvoiceId { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for FeeInvoiceLine entity with related data and hierarchical information.
    /// </summary>
    public class FeeInvoiceLineReferenceResponse
    {

        /// <summary>
        /// Gets or sets the FeeInvoiceLine identifier.
        /// </summary>
        public Int32 FeeInvoiceLineId { get; set; }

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
        /// Gets or sets the comma-separated names from FeeInvoiceLine.
        /// </summary>
      public string FeeInvoiceLineNames { get; set; }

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
