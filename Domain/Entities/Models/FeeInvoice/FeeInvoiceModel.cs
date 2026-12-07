using System;
using System.Collections.Generic;

namespace Entities.Models.FeeInvoice
{
    /// <summary>
    /// Represents the data model for FeeInvoice entity.
    /// </summary>
    public class FeeInvoiceModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Invoicenumber text value.
        /// </summary>
        public string Invoicenumber { get; set; }

        /// <summary>
        /// Gets or sets the Plantid identifier from Campus.
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Gets or sets the Plantid display value from Campus.
        /// </summary>
        public string? Plantid_Campus { get; set; }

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
        /// Gets or sets the Invoicedate date/time value.
        /// </summary>
        public DateOnly Invoicedate { get; set; }

        /// <summary>
        /// Gets or sets the Duedate date/time value.
        /// </summary>
        public DateOnly Duedate { get; set; }

        /// <summary>
        /// Gets or sets the Tuitionfee money value.
        /// </summary>
        public decimal Tuitionfee { get; set; }

        /// <summary>
        /// Gets or sets the Examfee money value.
        /// </summary>
        public decimal? Examfee { get; set; }

        /// <summary>
        /// Gets or sets the Hostelfee money value.
        /// </summary>
        public decimal? Hostelfee { get; set; }

        /// <summary>
        /// Gets or sets the Transportfee money value.
        /// </summary>
        public decimal? Transportfee { get; set; }

        /// <summary>
        /// Gets or sets the Latefee money value.
        /// </summary>
        public decimal? Latefee { get; set; }

        /// <summary>
        /// Gets or sets the Scholarshipdiscount money value.
        /// </summary>
        public decimal? Scholarshipdiscount { get; set; }

        /// <summary>
        /// Gets or sets the Netpayableamount money value.
        /// </summary>
        public decimal? Netpayableamount { get; set; }

        /// <summary>
        /// Gets or sets the Amountpaid money value.
        /// </summary>
        public decimal? Amountpaid { get; set; }

        /// <summary>
        /// Gets or sets the Balancedue money value.
        /// </summary>
        public decimal? Balancedue { get; set; }

        /// <summary>
        /// Gets or sets the Invoicestatus text value.
        /// </summary>
        public string Invoicestatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for FeeInvoice entity with related data and hierarchical information.
    /// </summary>
    public class FeeInvoiceReferenceResponse
    {

        /// <summary>
        /// Gets or sets the FeeInvoice identifier.
        /// </summary>
        public Int32 FeeInvoiceId { get; set; }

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
        /// Gets or sets the comma-separated names from FeeInvoice.
        /// </summary>
      public string FeeInvoiceNames { get; set; }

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
