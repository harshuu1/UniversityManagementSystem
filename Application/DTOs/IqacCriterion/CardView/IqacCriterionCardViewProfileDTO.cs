using DTOs;
namespace DTOs.IqacCriterion.CardView
{
    public class IqacCriterionCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Criterioncode
        /// </summary>
        public string Criterioncode { get; set; }

        /// <summary>
        /// Criteriontitle
        /// </summary>
        public string Criteriontitle { get; set; }

        /// <summary>
        /// Frameworkid
        /// </summary>
        public Int32 Frameworkid { get; set; }

        /// <summary>
        /// Frameworkid_AccreditationFrameworkIds
        /// </summary>
        public string? Frameworkid_AccreditationFrameworkIds { get; set; }

        /// <summary>
        /// Frameworkid_AccreditationFrameworkIds
        /// </summary>
        public string? Frameworkid_AccreditationFramework { get; set; }

        /// <summary>
        /// Maxweightage
        /// </summary>
        public decimal Maxweightage { get; set; }

        /// <summary>
        /// Criteriontype
        /// </summary>
        public string Criteriontype { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
