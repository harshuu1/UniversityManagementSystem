using DTOs;
namespace DTOs.ExamMarksEntry.CardView
{
    public class ExamMarksEntryCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Entrycode
        /// </summary>
        public string Entrycode { get; set; }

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
        /// Subjectid
        /// </summary>
        public Int32 Subjectid { get; set; }

        /// <summary>
        /// Subjectid_AcademicSubjectIds
        /// </summary>
        public string? Subjectid_AcademicSubjectIds { get; set; }

        /// <summary>
        /// Subjectid_AcademicSubjectIds
        /// </summary>
        public string? Subjectid_AcademicSubject { get; set; }

        /// <summary>
        /// Internalmarks
        /// </summary>
        public decimal Internalmarks { get; set; }

        /// <summary>
        /// Practicalmarks
        /// </summary>
        public decimal Practicalmarks { get; set; }

        /// <summary>
        /// Externalmarks
        /// </summary>
        public decimal Externalmarks { get; set; }

        /// <summary>
        /// Moderationgracemarks
        /// </summary>
        public decimal? Moderationgracemarks { get; set; }

        /// <summary>
        /// Totalmarks
        /// </summary>
        public decimal? Totalmarks { get; set; }

        /// <summary>
        /// Gradeawarded
        /// </summary>
        public string? Gradeawarded { get; set; }

        /// <summary>
        /// Isrevaluation
        /// </summary>
        public bool? Isrevaluation { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
