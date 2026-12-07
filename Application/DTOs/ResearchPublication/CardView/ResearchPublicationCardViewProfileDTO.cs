using DTOs;
namespace DTOs.ResearchPublication.CardView
{
    public class ResearchPublicationCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Publicationcode
        /// </summary>
        public string Publicationcode { get; set; }

        /// <summary>
        /// Papertitle
        /// </summary>
        public string Papertitle { get; set; }

        /// <summary>
        /// Facultyid
        /// </summary>
        public Int32 Facultyid { get; set; }

        /// <summary>
        /// Facultyid_FacultyMemberIds
        /// </summary>
        public string? Facultyid_FacultyMemberIds { get; set; }

        /// <summary>
        /// Facultyid_FacultyMemberIds
        /// </summary>
        public string? Facultyid_FacultyMember { get; set; }

        /// <summary>
        /// Researchprojectid
        /// </summary>
        public Int32? Researchprojectid { get; set; }

        /// <summary>
        /// Researchprojectid_ResearchProjectIds
        /// </summary>
        public string? Researchprojectid_ResearchProjectIds { get; set; }

        /// <summary>
        /// Researchprojectid_ResearchProjectIds
        /// </summary>
        public string? Researchprojectid_ResearchProject { get; set; }

        /// <summary>
        /// Publicationtype
        /// </summary>
        public string Publicationtype { get; set; }

        /// <summary>
        /// Impactfactor
        /// </summary>
        public decimal? Impactfactor { get; set; }

        /// <summary>
        /// Doilink
        /// </summary>
        public string? Doilink { get; set; }

        /// <summary>
        /// Publisheddate
        /// </summary>
        public DateOnly Publisheddate { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
