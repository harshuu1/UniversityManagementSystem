
namespace DTOs
{
    public class ReportMetadata
    {
        /// <summary> The file name of the report.</summary>
        public string? FileName { get; set; }

        /// <summary> The display name of the report.</summary>
        public string? DisplayName { get; set; }

        /// <summary> The file size of the report in bytes.</summary>
        public long FileSize { get; set; }

        /// <summary> The last modified date of the report.</summary>
        public DateTime LastModified { get; set; }

        /// <summary> The file extension of the report.</summary>
        public string? Extension { get; set; }

        /// <summary> Indicates whether the report supports parameters.</summary>
        public bool SupportsParameters { get; set; }

        /// <summary> The list of parameters associated with the report.</summary>
        public List<ReportParameter> Parameters { get; set; } = new List<ReportParameter>();
    }

    public class ReportParameter
    {
        /// <summary> The name of the report parameter.</summary>
        public string? Name { get; set; }

        /// <summary> The value of the report parameter.</summary>
        public object? Value { get; set; }

        /// <summary> The data type of the report parameter.</summary>
        public string? Type { get; set; }
    }

    public class ApiResponse<T>
    {
        /// <summary> Indicates whether the API request was successful.</summary>
        public bool Success { get; set; }

        /// <summary> The message describing the API response.</summary>
        public string? Message { get; set; }

        /// <summary> The response data returned by the API.</summary>
        public T? Data { get; set; }

        /// <summary> The timestamp when the response was generated (UTC).</summary>
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
