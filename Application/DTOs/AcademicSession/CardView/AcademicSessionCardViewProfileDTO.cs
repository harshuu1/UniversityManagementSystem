using DTOs;
namespace DTOs.AcademicSession.CardView
{
    public class AcademicSessionCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Sessioncode
        /// </summary>
        public string Sessioncode { get; set; }

        /// <summary>
        /// Sessionname
        /// </summary>
        public string Sessionname { get; set; }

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
        /// Startdate
        /// </summary>
        public DateOnly Startdate { get; set; }

        /// <summary>
        /// Enddate
        /// </summary>
        public DateOnly Enddate { get; set; }

        /// <summary>
        /// Iscurrentsession
        /// </summary>
        public bool? Iscurrentsession { get; set; }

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
