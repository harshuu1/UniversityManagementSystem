using DTOs;
namespace DTOs.AlumniProfile.CardView
{
    public class AlumniProfileCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Alumnicode
        /// </summary>
        public string Alumnicode { get; set; }

        /// <summary>
        /// Fullname
        /// </summary>
        public string Fullname { get; set; }

        /// <summary>
        /// Programid
        /// </summary>
        public Int32 Programid { get; set; }

        /// <summary>
        /// Programid_AcademicProgramIds
        /// </summary>
        public string? Programid_AcademicProgramIds { get; set; }

        /// <summary>
        /// Programid_AcademicProgramIds
        /// </summary>
        public string? Programid_AcademicProgram { get; set; }

        /// <summary>
        /// Graduationyear
        /// </summary>
        public int Graduationyear { get; set; }

        /// <summary>
        /// Currentorganization
        /// </summary>
        public string? Currentorganization { get; set; }

        /// <summary>
        /// Ismentoravailable
        /// </summary>
        public bool? Ismentoravailable { get; set; }

        /// <summary>
        /// Donationpledged
        /// </summary>
        public decimal? Donationpledged { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
