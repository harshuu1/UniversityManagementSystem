using DTOs;
namespace DTOs.StudentDocument.CardView
{
    public class StudentDocumentCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Documentref
        /// </summary>
        public string Documentref { get; set; }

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
        /// Documenttype
        /// </summary>
        public string Documenttype { get; set; }

        /// <summary>
        /// Versionno
        /// </summary>
        public string Versionno { get; set; }

        /// <summary>
        /// Verificationstatus
        /// </summary>
        public string Verificationstatus { get; set; }

        /// <summary>
        /// Documenturl
        /// </summary>
        public string? Documenturl { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
