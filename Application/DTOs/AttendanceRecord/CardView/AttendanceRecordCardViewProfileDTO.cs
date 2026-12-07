using DTOs;
namespace DTOs.AttendanceRecord.CardView
{
    public class AttendanceRecordCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Attendancecode
        /// </summary>
        public string Attendancecode { get; set; }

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
        /// Sessiondate
        /// </summary>
        public DateOnly Sessiondate { get; set; }

        /// <summary>
        /// Conductedclasses
        /// </summary>
        public decimal Conductedclasses { get; set; }

        /// <summary>
        /// Attendedclasses
        /// </summary>
        public decimal Attendedclasses { get; set; }

        /// <summary>
        /// Attendancepercent
        /// </summary>
        public decimal? Attendancepercent { get; set; }

        /// <summary>
        /// Capturesource
        /// </summary>
        public string Capturesource { get; set; }

        /// <summary>
        /// Shortagealert
        /// </summary>
        public bool? Shortagealert { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
