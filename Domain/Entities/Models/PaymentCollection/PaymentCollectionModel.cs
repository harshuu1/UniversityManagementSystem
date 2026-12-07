using System;
using System.Collections.Generic;

namespace Entities.Models.PaymentCollection
{
    /// <summary>
    /// Represents the data model for PaymentCollection entity.
    /// </summary>
    public class PaymentCollectionModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Receiptnumber text value.
        /// </summary>
        public string Receiptnumber { get; set; }

        /// <summary>
        /// Gets or sets the Feeinvoiceid identifier from FeeInvoice.
        /// </summary>
        public Int32 Feeinvoiceid { get; set; }

        /// <summary>
        /// Gets or sets the Feeinvoiceid display value from FeeInvoice.
        /// </summary>
        public string? Feeinvoiceid_FeeInvoice { get; set; }

        /// <summary>
        /// Gets or sets the Studentid identifier from StudentProfile.
        /// </summary>
        public Int32 Studentid { get; set; }

        /// <summary>
        /// Gets or sets the Studentid display value from StudentProfile.
        /// </summary>
        public string? Studentid_StudentProfile { get; set; }

        /// <summary>
        /// Gets or sets the Paymentdate date/time value.
        /// </summary>
        public DateTime Paymentdate { get; set; }

        /// <summary>
        /// Gets or sets the Paymentmode text value.
        /// </summary>
        public string Paymentmode { get; set; }

        /// <summary>
        /// Gets or sets the Gatewayref text value.
        /// </summary>
        public string? Gatewayref { get; set; }

        /// <summary>
        /// Gets or sets the Amountpaid money value.
        /// </summary>
        public decimal Amountpaid { get; set; }

        /// <summary>
        /// Gets or sets the Reconciliationstatus text value.
        /// </summary>
        public string Reconciliationstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for PaymentCollection entity with related data and hierarchical information.
    /// </summary>
    public class PaymentCollectionReferenceResponse
    {

        /// <summary>
        /// Gets or sets the PaymentCollection identifier.
        /// </summary>
        public Int32 PaymentCollectionId { get; set; }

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
        /// Gets or sets the comma-separated names from PaymentCollection.
        /// </summary>
      public string PaymentCollectionNames { get; set; }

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
