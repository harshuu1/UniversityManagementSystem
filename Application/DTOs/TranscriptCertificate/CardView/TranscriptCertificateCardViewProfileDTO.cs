using DTOs;
namespace DTOs.TranscriptCertificate.CardView
{
    public class TranscriptCertificateCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Certificateno
        /// </summary>
        public string Certificateno { get; set; }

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
        /// Certificatetype
        /// </summary>
        public string Certificatetype { get; set; }

        /// <summary>
        /// Finalcgpa
        /// </summary>
        public decimal Finalcgpa { get; set; }

        /// <summary>
        /// Issuedate
        /// </summary>
        public DateOnly Issuedate { get; set; }

        /// <summary>
        /// Verificationbarcode
        /// </summary>
        public string? Verificationbarcode { get; set; }
        /// RegistrarSignature
        public byte[]? RegistrarSignature { get; set; }
        /// <summary>
        /// Gets the RegistrarSignature signature as Base64 encoded string for display.
        /// </summary>
        public string? RegistrarSignatureBase64 => RegistrarSignature != null 
            ? $"data:image/png;base64,{Convert.ToBase64String(RegistrarSignature)}" 
            : null;

        /// <summary>
        /// Verificationstatus
        /// </summary>
        public string Verificationstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
