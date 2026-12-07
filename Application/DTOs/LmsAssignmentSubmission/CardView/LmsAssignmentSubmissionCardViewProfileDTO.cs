using DTOs;
namespace DTOs.LmsAssignmentSubmission.CardView
{
    public class LmsAssignmentSubmissionCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Submissionref
        /// </summary>
        public string Submissionref { get; set; }

        /// <summary>
        /// Lmscoursecontentid
        /// </summary>
        public Int32 Lmscoursecontentid { get; set; }

        /// <summary>
        /// Lmscoursecontentid_LmsCourseContentIds
        /// </summary>
        public string? Lmscoursecontentid_LmsCourseContentIds { get; set; }

        /// <summary>
        /// Lmscoursecontentid_LmsCourseContentIds
        /// </summary>
        public string? Lmscoursecontentid_LmsCourseContent { get; set; }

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
        /// Submittedat
        /// </summary>
        public DateTime Submittedat { get; set; }

        /// <summary>
        /// Marksawarded
        /// </summary>
        public decimal? Marksawarded { get; set; }

        /// <summary>
        /// Evaluationstatus
        /// </summary>
        public string Evaluationstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
