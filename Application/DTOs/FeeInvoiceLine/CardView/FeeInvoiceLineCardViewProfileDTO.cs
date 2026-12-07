using DTOs;
namespace DTOs.FeeInvoiceLine.CardView
{
    public class FeeInvoiceLineCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Linecode
        /// </summary>
        public string Linecode { get; set; }

        /// <summary>
        /// Feeheadid
        /// </summary>
        public Int32 Feeheadid { get; set; }

        /// <summary>
        /// Feeheadid_FeeHeadIds
        /// </summary>
        public string? Feeheadid_FeeHeadIds { get; set; }

        /// <summary>
        /// Feeheadid_FeeHeadIds
        /// </summary>
        public string? Feeheadid_FeeHead { get; set; }

        /// <summary>
        /// Quantity
        /// </summary>
        public decimal Quantity { get; set; }

        /// <summary>
        /// Unitfee
        /// </summary>
        public decimal Unitfee { get; set; }

        /// <summary>
        /// Discountamount
        /// </summary>
        public decimal? Discountamount { get; set; }

        /// <summary>
        /// Linetotal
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
}
