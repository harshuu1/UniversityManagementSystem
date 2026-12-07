using Entities.Models;

namespace ClientAdmin.Models.ExcelReportConfiguration
{
    public class ExcelReportConfigModel : CommonFields
    {
        /// <summary>
        /// Gets or sets the unique identifier of the report configuration.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the Excel report.
        /// </summary>
        public required string ReportName { get; set; }

        /// <summary>
        /// Gets or sets the description of the report.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Gets or sets the query ID used to retrieve header data.
        /// </summary>
        public int HeaderQueryId { get; set; }

        /// <summary>
        /// Gets or sets the name of the header query.
        /// </summary>
        public string? HeaderQueryName { get; set; }

        /// <summary>
        /// Gets or sets the list of header fields included in the report.
        /// </summary>
        public List<string> HeaderFields { get; set; } = new List<string>();

     
    }
}
