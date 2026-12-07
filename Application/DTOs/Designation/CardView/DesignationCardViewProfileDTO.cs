using DTOs;
namespace DTOs.Designation.CardView
{
    public class DesignationCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Designationcode
        /// </summary>
        public string Designationcode { get; set; }

        /// <summary>
        /// Designationtitle
        /// </summary>
        public string Designationtitle { get; set; }

        /// <summary>
        /// Category
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// Hierarchylevel
        /// </summary>
        public int Hierarchylevel { get; set; }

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
