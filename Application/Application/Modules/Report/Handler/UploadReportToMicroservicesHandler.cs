using MediatR;
using Microsoft.Extensions.Configuration;
using static Application.Modules.Report.Commands.ReportCommands;

namespace Application.Modules.Report.Handler
{
    public class UploadReportToMicroservicesHandler(IHttpClientFactory httpClientFactory, IConfiguration configuration) : IRequestHandler<UploadReportToMicroservicesCommand, bool>
    {
        private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;
        private readonly IConfiguration _configuration = configuration;

        public async Task<bool> Handle(UploadReportToMicroservicesCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var microservicesApiUrl = _configuration["TelerikReportMicroservices:ApiUrl"] ?? "https://172.16.16.110:7003";
                var httpClient = _httpClientFactory.CreateClient();

                using var content = new MultipartFormDataContent();
                using var fileStream = request.File.OpenReadStream();
                using var streamContent = new StreamContent(fileStream);

                streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(request.File.ContentType);
                content.Add(streamContent, "file", request.FileName);

                var response = await httpClient.PostAsync($"{microservicesApiUrl}/api/reports/upload", content, cancellationToken);
                response.EnsureSuccessStatusCode();

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
