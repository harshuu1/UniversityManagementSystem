using DTOs;
namespace DTOs.ExamSession.CardView
{
    public class ExamSessionCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Examsessioncode
        /// </summary>
        public string Examsessioncode { get; set; }

        /// <summary>
        /// Examtitle
        /// </summary>
        public string Examtitle { get; set; }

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
        /// Examtype
        /// </summary>
        public string Examtype { get; set; }

        /// <summary>
        /// Startdate
        /// </summary>
        public DateOnly Startdate { get; set; }

        /// <summary>
        /// Enddate
        /// </summary>
        public DateOnly Enddate { get; set; }

        /// <summary>
        /// Examstarttime
        /// </summary>
        public TimeSpan? Examstarttime { get; set; }

        /// <summary>
        /// Examduration
        /// </summary>
        public TimeSpan? Examduration { get; set; }

        /// <summary>
        /// Examstatus
        /// </summary>
        public string Examstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
