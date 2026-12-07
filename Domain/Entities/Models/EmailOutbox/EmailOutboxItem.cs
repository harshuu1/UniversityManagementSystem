using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Models.EmailOutbox
{   
    public class EmailOutboxItem
    {
        /// <summary>
        /// Unique identifier of the email job in the outbox table.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Optional reference to the user related to this email.
        /// Used for tracking and logging purposes.
        /// </summary>
        public int? UserId { get; set; }

        /// <summary>
        /// Email address of the recipient.
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Subject line of the email.
        /// </summary>
        public string Subject { get; set; } = string.Empty;

        /// <summary>
        /// Serialized JSON payload containing the email template model.
        /// The background worker deserializes this to build the email body.
        /// </summary>
        public string PayloadJson { get; set; } = string.Empty;

        /// <summary>
        /// Number of attempts made to send this email.
        /// Used for retry logic and failure handling.
        /// </summary>
        public int AttemptCount { get; set; }
    }
}
