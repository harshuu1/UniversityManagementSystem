using DTOs;
namespace DTOs.RoomVenue.CardView
{
    public class RoomVenueCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Roomcode
        /// </summary>
        public string Roomcode { get; set; }

        /// <summary>
        /// Roomname
        /// </summary>
        public string Roomname { get; set; }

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
        /// Venuetype
        /// </summary>
        public string Venuetype { get; set; }

        /// <summary>
        /// Seatingcapacity
        /// </summary>
        public int Seatingcapacity { get; set; }

        /// <summary>
        /// Isactive
        /// </summary>
        public bool? Isactive { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
