using DTOs;
namespace DTOs.PlacementDrive.CardView
{
    public class PlacementDriveCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Drivecode
        /// </summary>
        public string Drivecode { get; set; }

        /// <summary>
        /// Recruiterid
        /// </summary>
        public Int32 Recruiterid { get; set; }

        /// <summary>
        /// Recruiterid_RecruiterCompanyIds
        /// </summary>
        public string? Recruiterid_RecruiterCompanyIds { get; set; }

        /// <summary>
        /// Recruiterid_RecruiterCompanyIds
        /// </summary>
        public string? Recruiterid_RecruiterCompany { get; set; }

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
        /// Jobroletitle
        /// </summary>
        public string Jobroletitle { get; set; }

        /// <summary>
        /// Packagelpa
        /// </summary>
        public decimal Packagelpa { get; set; }

        /// <summary>
        /// Mincgpacutoff
        /// </summary>
        public decimal Mincgpacutoff { get; set; }

        /// <summary>
        /// Cgpabandrange Min
        /// </summary>
        public decimal? CgpabandrangeMin { get; set; }

        /// <summary>
        /// Cgpabandrange Max
        /// </summary>
        public decimal? CgpabandrangeMax { get; set; }

        /// <summary>
        /// Eligibleprograms
        /// </summary>
        public Int32? Eligibleprograms { get; set; }

        /// <summary>
        /// Eligibleprograms_AcademicProgramIds
        /// </summary>
        public string? Eligibleprograms_AcademicProgramIds { get; set; }

        /// <summary>
        /// Eligibleprograms_AcademicProgramIds
        /// </summary>
        public string? Eligibleprograms_AcademicProgram { get; set; }

        /// <summary>
        /// Drivedate
        /// </summary>
        public DateOnly Drivedate { get; set; }

        /// <summary>
        /// Drivestatus
        /// </summary>
        public string Drivestatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
