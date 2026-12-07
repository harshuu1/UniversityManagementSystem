using DTOs;
namespace DTOs.ClassTimetable.CardView
{
    public class ClassTimetableCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Slotcode
        /// </summary>
        public string Slotcode { get; set; }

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
        /// Semesternumber
        /// </summary>
        public int Semesternumber { get; set; }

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
        /// Roomvenueid
        /// </summary>
        public Int32 Roomvenueid { get; set; }

        /// <summary>
        /// Roomvenueid_RoomVenueIds
        /// </summary>
        public string? Roomvenueid_RoomVenueIds { get; set; }

        /// <summary>
        /// Roomvenueid_RoomVenueIds
        /// </summary>
        public string? Roomvenueid_RoomVenue { get; set; }

        /// <summary>
        /// Dayofweek
        /// </summary>
        public string Dayofweek { get; set; }

        /// <summary>
        /// Starttime
        /// </summary>
        public TimeSpan Starttime { get; set; }

        /// <summary>
        /// Sessionduration
        /// </summary>
        public TimeSpan Sessionduration { get; set; }

        /// <summary>
        /// Ispublished
        /// </summary>
        public bool? Ispublished { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
