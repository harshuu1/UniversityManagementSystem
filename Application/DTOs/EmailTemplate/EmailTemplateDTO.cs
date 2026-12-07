using System.ComponentModel.DataAnnotations;

namespace DTOs.EmailTemplate
{
    public class EmailTemplateDTO
    {
        /// <summary>The unique id of the EmailTemplate.</summary>
        public int ID { get; set; }

        /// <summary>Name of the email template.</summary>
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = string.Empty;

        /// <summary>Provides additional context or usage information.</summary>       
        public string Description { get; set; } = string.Empty;

        /// <summary> the subject line of the email.</summary>
        //[Required(ErrorMessage = "Subject is required")]
        //public string Subject { get; set; } = string.Empty;

        /// <summary> the list of recipients for the email.</summary>
        //[Required(ErrorMessage = "Recipients are required")]
        //public string Recipients { get; set; } = string.Empty;

        /// <summary> the HTML or plain text body of the email.</summary>
        [Required(ErrorMessage = "Email body is required")]
        public required string Body { get; set; }

        /// <summary> the  Header Table Id of tokens of the email body.</summary>
        public int? HeaderTableId { get; set; }

        /// <summary> the  Detail Tables Id of tokens of the email body.</summary>
        public List<int> DetailTableIds { get; set; } = new();
        /// <summary> the  Header Query Id of tokens of the email body.</summary>
        public int? HeaderQueryId { get; set; }
        /// <summary> the  Detail Query Id of tokens of the email body.</summary>
        public List<int> DetailQueryIds { get; set; } = new();
    }
}
