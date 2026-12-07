using DTOs;
namespace DTOs.AcademicCouncilMeeting.CardView
{
    public class AcademicCouncilMeetingCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Meetingcode
        /// </summary>
        public string Meetingcode { get; set; }

        /// <summary>
        /// Universityid
        /// </summary>
        public Int32 Universityid { get; set; }

        /// <summary>
        /// Universityid_UniversityIds
        /// </summary>
        public string? Universityid_UniversityIds { get; set; }

        /// <summary>
        /// Universityid_UniversityIds
        /// </summary>
        public string? Universityid_University { get; set; }

        /// <summary>
        /// Bodytype
        /// </summary>
        public string Bodytype { get; set; }

        /// <summary>
        /// Meetingdate
        /// </summary>
        public DateOnly Meetingdate { get; set; }

        /// <summary>
        /// Agendasummary
        /// </summary>
        public string Agendasummary { get; set; }

        /// <summary>
        /// Resolutionspassed
        /// </summary>
        public string? Resolutionspassed { get; set; }

        /// <summary>
        /// Meetingstatus
        /// </summary>
        public string Meetingstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
