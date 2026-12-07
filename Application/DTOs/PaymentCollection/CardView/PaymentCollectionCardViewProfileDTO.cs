using DTOs;
namespace DTOs.PaymentCollection.CardView
{
    public class PaymentCollectionCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Receiptnumber
        /// </summary>
        public string Receiptnumber { get; set; }

        /// <summary>
        /// Feeinvoiceid
        /// </summary>
        public Int32 Feeinvoiceid { get; set; }

        /// <summary>
        /// Feeinvoiceid_FeeInvoiceIds
        /// </summary>
        public string? Feeinvoiceid_FeeInvoiceIds { get; set; }

        /// <summary>
        /// Feeinvoiceid_FeeInvoiceIds
        /// </summary>
        public string? Feeinvoiceid_FeeInvoice { get; set; }

        /// <summary>
        /// Studentid
        /// </summary>
        public Int32 Studentid { get; set; }

        /// <summary>
        /// Studentid_StudentProfileIds
        /// </summary>
        public string? Studentid_StudentProfileIds { get; set; }

        /// <summary>
        /// Studentid_StudentProfileIds
        /// </summary>
        public string? Studentid_StudentProfile { get; set; }

        /// <summary>
        /// Paymentdate
        /// </summary>
        public DateTime Paymentdate { get; set; }

        /// <summary>
        /// Paymentmode
        /// </summary>
        public string Paymentmode { get; set; }

        /// <summary>
        /// Gatewayref
        /// </summary>
        public string? Gatewayref { get; set; }

        /// <summary>
        /// Amountpaid
        /// </summary>
        public decimal Amountpaid { get; set; }

        /// <summary>
        /// Reconciliationstatus
        /// </summary>
        public string Reconciliationstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
