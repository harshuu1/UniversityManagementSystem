using DTOs;
namespace DTOs.DisciplinaryCase.CardView
{
    public class DisciplinaryCaseCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Casenumber
        /// </summary>
        public string Casenumber { get; set; }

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
        /// Incidentdate
        /// </summary>
        public DateOnly Incidentdate { get; set; }

        /// <summary>
        /// Violationsummary
        /// </summary>
        public string Violationsummary { get; set; }

        /// <summary>
        /// Committeedecision
        /// </summary>
        public string? Committeedecision { get; set; }

        /// <summary>
        /// Casestatus
        /// </summary>
        public string Casestatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
