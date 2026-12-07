using DTOs;
namespace DTOs.StudentAcademicHistory.CardView
{
    public class StudentAcademicHistoryCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Historycode
        /// </summary>
        public string Historycode { get; set; }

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
        /// Semesternumber
        /// </summary>
        public int Semesternumber { get; set; }

        /// <summary>
        /// Creditsregistered
        /// </summary>
        public decimal Creditsregistered { get; set; }

        /// <summary>
        /// Creditsearned
        /// </summary>
        public decimal Creditsearned { get; set; }

        /// <summary>
        /// Semestersgpa
        /// </summary>
        public decimal Semestersgpa { get; set; }

        /// <summary>
        /// Cumulativecgpa
        /// </summary>
        public decimal Cumulativecgpa { get; set; }

        /// <summary>
        /// Promotionstatus
        /// </summary>
        public string Promotionstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
