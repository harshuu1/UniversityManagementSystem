using DTOs;
namespace DTOs.FeeStructure.CardView
{
    public class FeeStructureCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Structurecode
        /// </summary>
        public string Structurecode { get; set; }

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
        /// Academicsessionid
        /// </summary>
        public Int32 Academicsessionid { get; set; }

        /// <summary>
        /// Academicsessionid_AcademicSessionIds
        /// </summary>
        public string? Academicsessionid_AcademicSessionIds { get; set; }

        /// <summary>
        /// Academicsessionid_AcademicSessionIds
        /// </summary>
        public string? Academicsessionid_AcademicSession { get; set; }

        /// <summary>
        /// Semesternumber
        /// </summary>
        public int Semesternumber { get; set; }

        /// <summary>
        /// Tuitionfee
        /// </summary>
        public decimal Tuitionfee { get; set; }

        /// <summary>
        /// Examfee
        /// </summary>
        public decimal Examfee { get; set; }

        /// <summary>
        /// Developmentfee
        /// </summary>
        public decimal? Developmentfee { get; set; }

        /// <summary>
        /// Totalsemesterfee
        /// </summary>
        public decimal? Totalsemesterfee { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
