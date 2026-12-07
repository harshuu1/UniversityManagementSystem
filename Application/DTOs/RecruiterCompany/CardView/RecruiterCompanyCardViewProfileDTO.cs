using DTOs;
namespace DTOs.RecruiterCompany.CardView
{
    public class RecruiterCompanyCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Companycode
        /// </summary>
        public string Companycode { get; set; }

        /// <summary>
        /// Companyname
        /// </summary>
        public string Companyname { get; set; }

        /// <summary>
        /// Industrysector
        /// </summary>
        public string Industrysector { get; set; }

        /// <summary>
        /// Hrcontactname
        /// </summary>
        public string Hrcontactname { get; set; }

        /// <summary>
        /// Hremail
        /// </summary>
        public string Hremail { get; set; }

        /// <summary>
        /// Partnertierrating
        /// </summary>
        public int? Partnertierrating { get; set; }

        /// <summary>
        /// Isactive
        /// </summary>
        public bool? Isactive { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
