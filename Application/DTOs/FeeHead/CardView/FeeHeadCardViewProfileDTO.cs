using DTOs;
namespace DTOs.FeeHead.CardView
{
    public class FeeHeadCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Feeheadcode
        /// </summary>
        public string Feeheadcode { get; set; }

        /// <summary>
        /// Feeheadname
        /// </summary>
        public string Feeheadname { get; set; }

        /// <summary>
        /// Feecategory
        /// </summary>
        public string Feecategory { get; set; }

        /// <summary>
        /// Defaultamount
        /// </summary>
        public decimal Defaultamount { get; set; }

        /// <summary>
        /// Isrefundable
        /// </summary>
        public bool? Isrefundable { get; set; }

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
