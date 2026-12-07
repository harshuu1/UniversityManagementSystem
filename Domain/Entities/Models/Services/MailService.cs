namespace Entities.Models.Services
{
    public class SmtpSettings
    {
        /// <summary> The email address used for SMTP authentication.</summary>
        public string? Mail { get; set; }

        /// <summary> The password used for SMTP authentication.</summary>
        public string? Password { get; set; }

        /// <summary> The SMTP host server name.</summary>
        public string? Host { get; set; }

        /// <summary> The SMTP port number.</summary>
        public int Port { get; set; }
    }

    public class EmailRecipient
    {
        public string? Address { get; set; }
        public string? Name { get; set; }

        public EmailRecipient() { }

        public EmailRecipient(string address)
        {
            Address = address;
        }
    }

    public class MailModel
    {
        /// <summary> The list of email recipients.</summary>
        public List<EmailRecipient>? emailRecipient { get; set; }

        /// <summary> The single email recipient.</summary>
        public EmailRecipient? emailRecipient1 { get; set; } // SINGLE recipient, not list

        /// <summary> The subject of the email.</summary>
        public string? Subject { get; set; }

        /// <summary> The body content of the email.</summary>
        public string? Body { get; set; }

        /// <summary> The list of attachment file paths.</summary>
        public List<string>? Attachments { get; set; }
    }
}
