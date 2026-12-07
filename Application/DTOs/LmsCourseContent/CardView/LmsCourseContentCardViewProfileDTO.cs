using DTOs;
namespace DTOs.LmsCourseContent.CardView
{
    public class LmsCourseContentCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Modulecode
        /// </summary>
        public string Modulecode { get; set; }

        /// <summary>
        /// Contenttitle
        /// </summary>
        public string Contenttitle { get; set; }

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
        /// Facultyid
        /// </summary>
        public Int32 Facultyid { get; set; }

        /// <summary>
        /// Facultyid_FacultyMemberIds
        /// </summary>
        public string? Facultyid_FacultyMemberIds { get; set; }

        /// <summary>
        /// Facultyid_FacultyMemberIds
        /// </summary>
        public string? Facultyid_FacultyMember { get; set; }

        /// <summary>
        /// Contenttype
        /// </summary>
        public string Contenttype { get; set; }

        /// <summary>
        /// Resourceurl
        /// </summary>
        public string? Resourceurl { get; set; }

        /// <summary>
        /// Maxscore
        /// </summary>
        public decimal? Maxscore { get; set; }

        /// <summary>
        /// Duedate
        /// </summary>
        public DateOnly? Duedate { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
