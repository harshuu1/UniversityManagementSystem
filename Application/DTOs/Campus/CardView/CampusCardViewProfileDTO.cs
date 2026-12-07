using DTOs;
namespace DTOs.Campus.CardView
{
    public class CampusCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Campuscode
        /// </summary>
        public string Campuscode { get; set; }

        /// <summary>
        /// Campusname
        /// </summary>
        public string Campusname { get; set; }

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
        /// Campusdirector
        /// </summary>
        public string? Campusdirector { get; set; }

        /// <summary>
        /// City
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// State
        /// </summary>
        public string State { get; set; }

        /// <summary>
        /// Address
        /// </summary>
        public string? Address { get; set; }

        /// <summary>
        /// Themecolor
        /// </summary>
        public string? Themecolor { get; set; }

        /// <summary>
        /// Ismaincampus
        /// </summary>
        public bool? Ismaincampus { get; set; }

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
