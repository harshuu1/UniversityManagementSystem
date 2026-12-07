using DTOs;
namespace DTOs.HostelRoomAllocation.CardView
{
    public class HostelRoomAllocationCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Allocationcode
        /// </summary>
        public string Allocationcode { get; set; }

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
        /// Hostelbuildingid
        /// </summary>
        public Int32 Hostelbuildingid { get; set; }

        /// <summary>
        /// Hostelbuildingid_HostelBuildingIds
        /// </summary>
        public string? Hostelbuildingid_HostelBuildingIds { get; set; }

        /// <summary>
        /// Hostelbuildingid_HostelBuildingIds
        /// </summary>
        public string? Hostelbuildingid_HostelBuilding { get; set; }

        /// <summary>
        /// Roomnumber
        /// </summary>
        public string Roomnumber { get; set; }

        /// <summary>
        /// Bednumber
        /// </summary>
        public string Bednumber { get; set; }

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
        /// Annualhostelfee
        /// </summary>
        public decimal Annualhostelfee { get; set; }

        /// <summary>
        /// Moveindate
        /// </summary>
        public DateOnly Moveindate { get; set; }

        /// <summary>
        /// Allocationstatus
        /// </summary>
        public string Allocationstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
