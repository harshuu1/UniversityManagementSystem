namespace DTOs.PdfReportConfiguration
{
    public class PRCGridDto
    {
        /// <summary>///The unique id of the PdfReportConfiguration./// </summary>
        public int Id { get; set; }

        /// <summary>///The unique name of the PdfReportConfiguration./// </summary>
        public required string Name { get; set; }

        /// <summary>///The unique UploadReportPath of the PdfReportConfiguration./// </summary>
        public string? UploadReportPath { get; set; }

        public string HeaderQueryName { get; set; } = string.Empty;

        public string DetailQueryName { get; set; } = string.Empty;
    }
}
