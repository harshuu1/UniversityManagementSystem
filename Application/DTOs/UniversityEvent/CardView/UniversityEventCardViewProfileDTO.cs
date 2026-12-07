using DTOs;
namespace DTOs.UniversityEvent.CardView
{
    public class UniversityEventCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Eventcode
        /// </summary>
        public string Eventcode { get; set; }

        /// <summary>
        /// Eventtitle
        /// </summary>
        public string Eventtitle { get; set; }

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
        /// Eventcategory
        /// </summary>
        public string Eventcategory { get; set; }

        /// <summary>
        /// Eventdate
        /// </summary>
        public DateTime Eventdate { get; set; }

        /// <summary>
        /// Eventduration
        /// </summary>
        public TimeSpan? Eventduration { get; set; }

        /// <summary>
        /// Venueid
        /// </summary>
        public Int32? Venueid { get; set; }

        /// <summary>
        /// Venueid_RoomVenueIds
        /// </summary>
        public string? Venueid_RoomVenueIds { get; set; }

        /// <summary>
        /// Venueid_RoomVenueIds
        /// </summary>
        public string? Venueid_RoomVenue { get; set; }

        /// <summary>
        /// Eventstatus
        /// </summary>
        public string Eventstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
