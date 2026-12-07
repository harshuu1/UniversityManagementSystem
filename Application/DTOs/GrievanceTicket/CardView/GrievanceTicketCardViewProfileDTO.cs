using DTOs;
namespace DTOs.GrievanceTicket.CardView
{
    public class GrievanceTicketCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Ticketnumber
        /// </summary>
        public string Ticketnumber { get; set; }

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
        public Int32? Studentid { get; set; }

        /// <summary>
        /// Studentid_StudentProfileIds
        /// </summary>
        public string? Studentid_StudentProfileIds { get; set; }

        /// <summary>
        /// Studentid_StudentProfileIds
        /// </summary>
        public string? Studentid_StudentProfile { get; set; }

        /// <summary>
        /// Category
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// Priority
        /// </summary>
        public string Priority { get; set; }

        /// <summary>
        /// Description
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Ticketstatus
        /// </summary>
        public string Ticketstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
