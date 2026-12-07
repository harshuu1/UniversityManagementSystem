using DTOs;
namespace DTOs.AccreditationFramework.CardView
{
    public class AccreditationFrameworkCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Frameworkcode
        /// </summary>
        public string Frameworkcode { get; set; }

        /// <summary>
        /// Frameworkname
        /// </summary>
        public string Frameworkname { get; set; }

        /// <summary>
        /// Versionyear
        /// </summary>
        public string Versionyear { get; set; }

        /// <summary>
        /// Maxscorescale
        /// </summary>
        public decimal Maxscorescale { get; set; }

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
