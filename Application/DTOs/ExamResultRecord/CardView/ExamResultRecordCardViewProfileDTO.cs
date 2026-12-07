using DTOs;
namespace DTOs.ExamResultRecord.CardView
{
    public class ExamResultRecordCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Resultrefno
        /// </summary>
        public string Resultrefno { get; set; }

        /// <summary>
        /// Examsessionid
        /// </summary>
        public Int32 Examsessionid { get; set; }

        /// <summary>
        /// Examsessionid_ExamSessionIds
        /// </summary>
        public string? Examsessionid_ExamSessionIds { get; set; }

        /// <summary>
        /// Examsessionid_ExamSessionIds
        /// </summary>
        public string? Examsessionid_ExamSession { get; set; }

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
        /// Semesternumber
        /// </summary>
        public int Semesternumber { get; set; }

        /// <summary>
        /// Totalcredits
        /// </summary>
        public decimal Totalcredits { get; set; }

        /// <summary>
        /// Semestersgpa
        /// </summary>
        public decimal Semestersgpa { get; set; }

        /// <summary>
        /// Cumulativecgpa
        /// </summary>
        public decimal Cumulativecgpa { get; set; }

        /// <summary>
        /// Backlogcount
        /// </summary>
        public int? Backlogcount { get; set; }

        /// <summary>
        /// Resultoutcome
        /// </summary>
        public string Resultoutcome { get; set; }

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
