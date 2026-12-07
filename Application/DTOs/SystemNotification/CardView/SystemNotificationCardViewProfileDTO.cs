using DTOs;
namespace DTOs.SystemNotification.CardView
{
    public class SystemNotificationCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Noticecode
        /// </summary>
        public string Noticecode { get; set; }

        /// <summary>
        /// Title
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Message
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Noticecategory
        /// </summary>
        public string Noticecategory { get; set; }

        /// <summary>
        /// Deliverychannel
        /// </summary>
        public string Deliverychannel { get; set; }

        /// <summary>
        /// Targetcampuses
        /// </summary>
        public Int32? Targetcampuses { get; set; }

        /// <summary>
        /// Targetcampuses_CampusIds
        /// </summary>
        public string? Targetcampuses_CampusIds { get; set; }

        /// <summary>
        /// Targetcampuses_CampusIds
        /// </summary>
        public string? Targetcampuses_Campus { get; set; }

        /// <summary>
        /// Targetaudience
        /// </summary>
        public string? Targetaudience { get; set; }

        /// <summary>
        /// Noticecolor
        /// </summary>
        public string? Noticecolor { get; set; }

        /// <summary>
        /// Sentat
        /// </summary>
        public DateTime? Sentat { get; set; }

        /// <summary>
        /// Isurgent
        /// </summary>
        public bool? Isurgent { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
