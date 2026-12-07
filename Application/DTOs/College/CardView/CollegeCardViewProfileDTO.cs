using DTOs;
namespace DTOs.College.CardView
{
    public class CollegeCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Collegecode
        /// </summary>
        public string Collegecode { get; set; }

        /// <summary>
        /// Collegename
        /// </summary>
        public string Collegename { get; set; }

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
        /// Principalname
        /// </summary>
        public string? Principalname { get; set; }

        /// <summary>
        /// Collegetype
        /// </summary>
        public string Collegetype { get; set; }

        /// <summary>
        /// Aicteornmccode
        /// </summary>
        public string? Aicteornmccode { get; set; }

        /// <summary>
        /// Isautonomous
        /// </summary>
        public bool? Isautonomous { get; set; }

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
