namespace DTOs.SystemNotification.List
{
    public class SystemNotificationListProfileDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Noticecode
        /// </summary>
        public string? Noticecode { get; set; }

        /// <summary>
        /// Title
        /// </summary>
        public string? Title { get; set; }

        /// <summary>
        /// Noticecategory
        /// </summary>
        public string? Noticecategory { get; set; }

        /// <summary>
        /// Deliverychannel
        /// </summary>
        public string? Deliverychannel { get; set; }

        /// <summary>
        /// Targetaudience
        /// </summary>
        public string? Targetaudience { get; set; }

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
