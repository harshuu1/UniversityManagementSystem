using DTOs;
namespace DTOs.ExamRegistration.CardView
{
    public class ExamRegistrationCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Hallticketno
        /// </summary>
        public string Hallticketno { get; set; }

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
        /// Examcenterid
        /// </summary>
        public Int32 Examcenterid { get; set; }

        /// <summary>
        /// Examcenterid_RoomVenueIds
        /// </summary>
        public string? Examcenterid_RoomVenueIds { get; set; }

        /// <summary>
        /// Examcenterid_RoomVenueIds
        /// </summary>
        public string? Examcenterid_RoomVenue { get; set; }

        /// <summary>
        /// Seatnumber
        /// </summary>
        public string Seatnumber { get; set; }

        /// <summary>
        /// Isattendanceeligible
        /// </summary>
        public bool Isattendanceeligible { get; set; }

        /// <summary>
        /// Isfeecleared
        /// </summary>
        public bool Isfeecleared { get; set; }

        /// <summary>
        /// Hallticketbarcode
        /// </summary>
        public string? Hallticketbarcode { get; set; }

        /// <summary>
        /// Registrationstatus
        /// </summary>
        public string Registrationstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
