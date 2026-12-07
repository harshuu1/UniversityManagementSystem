using DTOs;
namespace DTOs.ResearchProject.CardView
{
    public class ResearchProjectCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Grantcode
        /// </summary>
        public string Grantcode { get; set; }

        /// <summary>
        /// Projecttitle
        /// </summary>
        public string Projecttitle { get; set; }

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
        /// Principalinvestigatorid
        /// </summary>
        public Int32 Principalinvestigatorid { get; set; }

        /// <summary>
        /// Principalinvestigatorid_FacultyMemberIds
        /// </summary>
        public string? Principalinvestigatorid_FacultyMemberIds { get; set; }

        /// <summary>
        /// Principalinvestigatorid_FacultyMemberIds
        /// </summary>
        public string? Principalinvestigatorid_FacultyMember { get; set; }

        /// <summary>
        /// Fundingagency
        /// </summary>
        public string Fundingagency { get; set; }

        /// <summary>
        /// Sanctionedgrant
        /// </summary>
        public decimal Sanctionedgrant { get; set; }

        /// <summary>
        /// Ethicscleared
        /// </summary>
        public bool? Ethicscleared { get; set; }

        /// <summary>
        /// Workflowstatus
        /// </summary>
        public string Workflowstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
