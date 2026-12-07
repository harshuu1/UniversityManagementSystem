using DTOs;
namespace DTOs.Department.CardView
{
    public class DepartmentCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Departmentcode
        /// </summary>
        public string Departmentcode { get; set; }

        /// <summary>
        /// Departmentname
        /// </summary>
        public string Departmentname { get; set; }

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
        /// Collegeid
        /// </summary>
        public Int32 Collegeid { get; set; }

        /// <summary>
        /// Collegeid_CollegeIds
        /// </summary>
        public string? Collegeid_CollegeIds { get; set; }

        /// <summary>
        /// Collegeid_CollegeIds
        /// </summary>
        public string? Collegeid_College { get; set; }

        /// <summary>
        /// Hodname
        /// </summary>
        public string? Hodname { get; set; }

        /// <summary>
        /// Departmentemail
        /// </summary>
        public string? Departmentemail { get; set; }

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
