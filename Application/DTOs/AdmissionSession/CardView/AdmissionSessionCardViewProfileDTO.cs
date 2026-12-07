using DTOs;
namespace DTOs.AdmissionSession.CardView
{
    public class AdmissionSessionCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Sessioncode
        /// </summary>
        public string Sessioncode { get; set; }

        /// <summary>
        /// Title
        /// </summary>
        public string Title { get; set; }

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
        /// Approvedintakeseats
        /// </summary>
        public int Approvedintakeseats { get; set; }

        /// <summary>
        /// Mineligibilitypercent
        /// </summary>
        public decimal Mineligibilitypercent { get; set; }

        /// <summary>
        /// Applicationstartdate
        /// </summary>
        public DateOnly Applicationstartdate { get; set; }

        /// <summary>
        /// Applicationenddate
        /// </summary>
        public DateOnly Applicationenddate { get; set; }

        /// <summary>
        /// Applicationfee
        /// </summary>
        public decimal Applicationfee { get; set; }

        /// <summary>
        /// Sessionstatus
        /// </summary>
        public string Sessionstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
