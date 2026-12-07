using DTOs;
namespace DTOs.PlacementOffer.CardView
{
    public class PlacementOfferCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Offercode
        /// </summary>
        public string Offercode { get; set; }

        /// <summary>
        /// Placementdriveid
        /// </summary>
        public Int32 Placementdriveid { get; set; }

        /// <summary>
        /// Placementdriveid_PlacementDriveIds
        /// </summary>
        public string? Placementdriveid_PlacementDriveIds { get; set; }

        /// <summary>
        /// Placementdriveid_PlacementDriveIds
        /// </summary>
        public string? Placementdriveid_PlacementDrive { get; set; }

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
        /// Offeredctclpa
        /// </summary>
        public decimal Offeredctclpa { get; set; }

        /// <summary>
        /// Offerdate
        /// </summary>
        public DateOnly Offerdate { get; set; }

        /// <summary>
        /// Offerstatus
        /// </summary>
        public string Offerstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
