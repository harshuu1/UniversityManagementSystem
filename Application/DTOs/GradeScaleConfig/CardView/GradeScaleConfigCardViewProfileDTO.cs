using DTOs;
namespace DTOs.GradeScaleConfig.CardView
{
    public class GradeScaleConfigCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Regulationcode
        /// </summary>
        public string Regulationcode { get; set; }

        /// <summary>
        /// Gradeletter
        /// </summary>
        public string Gradeletter { get; set; }

        /// <summary>
        /// Minpercentage
        /// </summary>
        public decimal Minpercentage { get; set; }

        /// <summary>
        /// Maxpercentage
        /// </summary>
        public decimal Maxpercentage { get; set; }

        /// <summary>
        /// Gradepoints
        /// </summary>
        public decimal Gradepoints { get; set; }

        /// <summary>
        /// Ispassgrade
        /// </summary>
        public bool Ispassgrade { get; set; }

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
