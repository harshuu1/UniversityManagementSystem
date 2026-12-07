using DTOs;
namespace DTOs.ScholarshipAward.CardView
{
    public class ScholarshipAwardCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Awardcode
        /// </summary>
        public string Awardcode { get; set; }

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
        /// Schemeid
        /// </summary>
        public Int32 Schemeid { get; set; }

        /// <summary>
        /// Schemeid_ScholarshipSchemeIds
        /// </summary>
        public string? Schemeid_ScholarshipSchemeIds { get; set; }

        /// <summary>
        /// Schemeid_ScholarshipSchemeIds
        /// </summary>
        public string? Schemeid_ScholarshipScheme { get; set; }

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
        /// Awardamount
        /// </summary>
        public decimal Awardamount { get; set; }

        /// <summary>
        /// Approvalstatus
        /// </summary>
        public string Approvalstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
