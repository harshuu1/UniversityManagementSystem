using DTOs;
namespace DTOs.HostelBuilding.CardView
{
    public class HostelBuildingCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Hostelcode
        /// </summary>
        public string Hostelcode { get; set; }

        /// <summary>
        /// Hostelname
        /// </summary>
        public string Hostelname { get; set; }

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
        /// Hosteltype
        /// </summary>
        public string Hosteltype { get; set; }

        /// <summary>
        /// Totalrooms
        /// </summary>
        public int Totalrooms { get; set; }

        /// <summary>
        /// Totalbeds
        /// </summary>
        public int Totalbeds { get; set; }

        /// <summary>
        /// Wardenname
        /// </summary>
        public string Wardenname { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
