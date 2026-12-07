using Microsoft.AspNetCore.Http;

namespace Entities.Models.PdfReportConfiguration
{
    /// <summary>
    /// Represents configuration settings used for generating PDF reports.
    /// </summary>
    public class PdfReportConfigurationModel : CommonFields
    {
        /// <summary>
        /// Unique identifier of the PDF report configuration.
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// Display name of the PDF report configuration.
        /// </summary>
        public required string Name { get; set; }
        /// <summary>
        /// Reference ID of the predefined query used for the header section of the report.
        /// </summary>
        public required int HeaderQuery { get; set; }
        /// <summary>
        /// Reference ID of the predefined query used for the detail section of the report.
        /// </summary>
        public required int DetailQuery { get; set; }
        /// <summary>
        /// This file is saved physically and only its file name is stored in the database.
        /// </summary>
        public IFormFile? UploadReport { get; set; }
        /// <summary>
        /// Used when multi-page PDF structure is required.
        /// </summary>
        public IFormFile? UploadContinuationReport { get; set; }

        /// <summary>
        /// Stored in the database for retrieval during PDF generation.
        /// </summary>
        public string? UploadReportPath { get; set; }

        /// <summary>
        /// Stored in the database for use on additional PDF pages.
        /// </summary>
        public string? ContinuationReportFilePath { get; set; }

        /// <summary>
        /// Maximum number of detail records allowed on the first page of the PDF.
        /// </summary>
        public int? MaxDetailRecordsFirstPage { get; set; }
        /// <summary>
        /// Number of detail records allowed on continuation pages after the first page.
        /// </summary>
        public int? ContinuationPageDetailCount { get; set; }
        /// <summary>
        /// Display name of the header query (not stored in the database).
        /// </summary>
        public string? HeaderQueryName { get; set; }
        /// <summary>
        /// Display name of the detail query (not stored in the database).
        /// </summary>
        public string? DetailQueryName { get; set; }
        /// <summary>
        /// Display name of the query field (not stored in the database).
        /// </summary>
        public string? QueryFieldName { get; set; }

    }
}
