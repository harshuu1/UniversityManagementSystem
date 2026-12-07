using DTOs;
namespace DTOs.FeeInvoice.CardView
{
    public class FeeInvoiceCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Invoicenumber
        /// </summary>
        public string Invoicenumber { get; set; }

        /// <summary>
        /// Plantid
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Plantid_CampusIds
        /// </summary>
        public string? Plantid_CampusIds { get; set; }

        /// <summary>
        /// Plantid_CampusIds
        /// </summary>
        public string? Plantid_Campus { get; set; }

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
        /// Academicsessionid
        /// </summary>
        public Int32 Academicsessionid { get; set; }

        /// <summary>
        /// Academicsessionid_AcademicSessionIds
        /// </summary>
        public string? Academicsessionid_AcademicSessionIds { get; set; }

        /// <summary>
        /// Academicsessionid_AcademicSessionIds
        /// </summary>
        public string? Academicsessionid_AcademicSession { get; set; }

        /// <summary>
        /// Invoicedate
        /// </summary>
        public DateOnly Invoicedate { get; set; }

        /// <summary>
        /// Duedate
        /// </summary>
        public DateOnly Duedate { get; set; }

        /// <summary>
        /// Tuitionfee
        /// </summary>
        public decimal Tuitionfee { get; set; }

        /// <summary>
        /// Examfee
        /// </summary>
        public decimal? Examfee { get; set; }

        /// <summary>
        /// Hostelfee
        /// </summary>
        public decimal? Hostelfee { get; set; }

        /// <summary>
        /// Transportfee
        /// </summary>
        public decimal? Transportfee { get; set; }

        /// <summary>
        /// Latefee
        /// </summary>
        public decimal? Latefee { get; set; }

        /// <summary>
        /// Scholarshipdiscount
        /// </summary>
        public decimal? Scholarshipdiscount { get; set; }

        /// <summary>
        /// Netpayableamount
        /// </summary>
        public decimal? Netpayableamount { get; set; }

        /// <summary>
        /// Amountpaid
        /// </summary>
        public decimal? Amountpaid { get; set; }

        /// <summary>
        /// Balancedue
        /// </summary>
        public decimal? Balancedue { get; set; }

        /// <summary>
        /// Invoicestatus
        /// </summary>
        public string Invoicestatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
