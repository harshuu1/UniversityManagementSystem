using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace Services
{
    public interface IReportsService
    {
        Task<byte[]> DownloadReportPdfAsync(string reportName, int? id = null);
        Task<string> GetReportViewerUrlAsync(string reportName, int? id = null);
        Task<string> GetReportPdfPathAsync(string reportName, int? id = null);
    }

    public class ReportsService : IReportsService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ReportsService(IHttpClientFactory httpClientFactory, IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<byte[]> DownloadReportPdfAsync(string reportName, int? id = null)
        {
            var httpClient = _httpClientFactory.CreateClient();
            var apiUrl = _configuration["TelerikReports:ApiUrl"] ?? "https://172.16.16.110:7003";
            var url = $"{apiUrl}/api/reports/download/{reportName}?id={id ?? 0}";

            var token = _httpContextAccessor.HttpContext?.Request.Headers["Authorization"].ToString();
            if (!string.IsNullOrEmpty(token)) httpClient.DefaultRequestHeaders.Add("Authorization", token);

            var connectionString = _configuration.GetConnectionString("connection");
            if (!string.IsNullOrEmpty(connectionString))
                httpClient.DefaultRequestHeaders.Add("X-Connection-String", connectionString);

            var response = await httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Report API error: {response.StatusCode} - {error}");
            }

            var bytes = await response.Content.ReadAsByteArrayAsync();
            if (bytes == null || bytes.Length == 0)
                throw new Exception("Report API returned empty response");

            return bytes;
        }

        public Task<string> GetReportViewerUrlAsync(string reportName, int? id = null)
        {
            var uiUrl = _configuration["TelerikReports:UIUrl"] ?? "https://172.16.16.110:7004";
            var url = $"{uiUrl}/Reports/ViewReport?reportName={reportName}&id={id ?? 0}";
            return Task.FromResult(url);
        }

        public async Task<string> GetReportPdfPathAsync(string reportName, int? id = null)
        {
            var pdfBytes = await DownloadReportPdfAsync(reportName, id);
            var tempPath = Path.Combine(Path.GetTempPath(), $"{Path.GetFileNameWithoutExtension(reportName)}_{id ?? 0}_{Guid.NewGuid()}.pdf");
            await File.WriteAllBytesAsync(tempPath, pdfBytes);
            return tempPath;
        }
    }
}
