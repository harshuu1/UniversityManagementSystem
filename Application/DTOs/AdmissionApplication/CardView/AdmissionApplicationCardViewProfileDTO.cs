using DTOs;
namespace DTOs.AdmissionApplication.CardView
{
    public class AdmissionApplicationCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Applicationnumber
        /// </summary>
        public string Applicationnumber { get; set; }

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
        /// Admissionsessionid
        /// </summary>
        public Int32 Admissionsessionid { get; set; }

        /// <summary>
        /// Admissionsessionid_AdmissionSessionIds
        /// </summary>
        public string? Admissionsessionid_AdmissionSessionIds { get; set; }

        /// <summary>
        /// Admissionsessionid_AdmissionSessionIds
        /// </summary>
        public string? Admissionsessionid_AdmissionSession { get; set; }

        /// <summary>
        /// Programid
        /// </summary>
        public Int32 Programid { get; set; }

        /// <summary>
        /// Programid_AcademicProgramIds
        /// </summary>
        public string? Programid_AcademicProgramIds { get; set; }

        /// <summary>
        /// Programid_AcademicProgramIds
        /// </summary>
        public string? Programid_AcademicProgram { get; set; }

        /// <summary>
        /// Applicantname
        /// </summary>
        public string Applicantname { get; set; }

        /// <summary>
        /// Applicantemail
        /// </summary>
        public string Applicantemail { get; set; }

        /// <summary>
        /// Phonenumber
        /// </summary>
        public string Phonenumber { get; set; }

        /// <summary>
        /// Admissioncategory
        /// </summary>
        public string Admissioncategory { get; set; }

        /// <summary>
        /// Qualifyingpercent
        /// </summary>
        public decimal Qualifyingpercent { get; set; }

        /// <summary>
        /// Entrancescore
        /// </summary>
        public decimal Entrancescore { get; set; }

        /// <summary>
        /// Compositemeritscore
        /// </summary>
        public decimal? Compositemeritscore { get; set; }

        /// <summary>
        /// Meritrank
        /// </summary>
        public int? Meritrank { get; set; }
        /// ApplicantSignature
        public byte[]? ApplicantSignature { get; set; }
        /// <summary>
        /// Gets the ApplicantSignature signature as Base64 encoded string for display.
        /// </summary>
        public string? ApplicantSignatureBase64 => ApplicantSignature != null 
            ? $"data:image/png;base64,{Convert.ToBase64String(ApplicantSignature)}" 
            : null;

        /// <summary>
        /// Applicationfeepaid
        /// </summary>
        public bool? Applicationfeepaid { get; set; }

        /// <summary>
        /// Documentsverified
        /// </summary>
        public bool? Documentsverified { get; set; }

        /// <summary>
        /// Seatallocated
        /// </summary>
        public bool? Seatallocated { get; set; }

        /// <summary>
        /// Workflowstatus
        /// </summary>
        public string Workflowstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
