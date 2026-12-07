using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace DTOs.PdfReportConfiguration
{
    public class PRCDto
    {
        /// <summary>The unique id of the PdfReportConfiguration.</summary>
        public int Id { get; set; }

        /// <summary>The name of the PdfReportConfiguration.</summary>
        [Required(ErrorMessage = "Report name is required")]
        public required string Name { get; set; }

        /// <summary>The uploaded report file.</summary>
        public IFormFile? UploadReport { get; set; }

        /// <summary>The file path of the uploaded report.</summary>
        public string? UploadReportPath { get; set; }

        /// <summary>The uploaded continuation report file.</summary>
        public IFormFile? UploadContinuationReport { get; set; }

        /// <summary>Maximum number of detail records on the first page.</summary>
        public int? MaxDetailRecordsFirstPage { get; set; }

        /// <summary>Number of detail records per continuation page.</summary>
        public int? ContinuationPageDetailCount { get; set; }

        /// <summary>The file path of the continuation report.</summary>
        public string? ContinuationReportFilePath { get; set; }

        /// <summary>The query id for control mapping.</summary>
        public int? QueryId { get; set; }

        /// <summary>The detail query id for control mapping.</summary>
        public int? DetailQueryId { get; set; }

        /// <summary>The entity id for control mapping.</summary>
        public int? EntityId { get; set; }

        /// <summary>The list of detail entity ids for control mapping.</summary>
        public List<int>? DetailEntityIds { get; set; }
    }
}