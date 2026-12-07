namespace Entities.Models.EmailTemplate
{
    public class EmailTemplateModel : CommonFields
    {
        public int ID { get; set; }
        /// <summary> name of the email template.</summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>Provides additional context or usage information.</summary>
        public string Description { get; set; } = string.Empty;

        // TODO : Use in future
        /// <summary> the subject line of the email.</summary>
        //public string? Subject { get; set; }
        /// <summary> the list of recipients for the email.</summary>
        //public string? Recipients { get; set; }
        /// <summary> the HTML or plain text body of the email.</summary>
        public string? Body { get; set; }
        /// <summary> the  Header Table Id of tokens of the email body.</summary>
        public int? HeaderTableId { get; set; }
        /// <summary> the header query id </summary>
        public int? HeaderQueryId { get; set; }
        /// <summary> the  Detail Tables Id of tokens of the email body.</summary>
        public List<int> DetailTableIds { get; set; } = new();
        /// <summary> the detail query id </summary>
        public List<int> DetailQueryIds { get; set; } = new();
    }
}
