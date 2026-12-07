using DTOs;
namespace DTOs.Curriculum.CardView
{
    public class CurriculumCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Curriculumcode
        /// </summary>
        public string Curriculumcode { get; set; }

        /// <summary>
        /// Curriculumtitle
        /// </summary>
        public string Curriculumtitle { get; set; }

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
        /// Applicablecohortfrom
        /// </summary>
        public string Applicablecohortfrom { get; set; }

        /// <summary>
        /// Versionnumber
        /// </summary>
        public string Versionnumber { get; set; }

        /// <summary>
        /// Effectivefromdate
        /// </summary>
        public DateOnly Effectivefromdate { get; set; }

        /// <summary>
        /// Syllabusoverview
        /// </summary>
        public string? Syllabusoverview { get; set; }

        /// <summary>
        /// Isapprovedbybos
        /// </summary>
        public bool? Isapprovedbybos { get; set; }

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
