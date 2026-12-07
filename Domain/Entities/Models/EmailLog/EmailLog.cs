namespace Entities.Models.EmailLog
{
    public class EmailLog
    {
        /// <summary> The unique id of the Email Log.</summary>
        public int Id { get; set; }

        /// <summary> The UserId associated with the Email (null for system emails).</summary>
        public int? UserId { get; set; }

        /// <summary> The recipient email address.</summary>
        public string? EmailTo { get; set; }

        /// <summary> The subject of the email.</summary>
        public string? Subject { get; set; }

        /// <summary> The delivery status of the email (Success / Failed).</summary>
        public string? Status { get; set; }

        /// <summary> errormessage contains what type of error it is. </summary>
        public string? ErrorMessage { get; set; }

        /// <summary> The date and time when the email was sent.</summary>
        public DateTime SentAt { get; set; }
    }
}
