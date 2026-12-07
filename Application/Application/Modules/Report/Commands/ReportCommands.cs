using DTOs.Report;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Application.Modules.Report.Commands
{
    public class ReportCommands
    {
        // Create Report
        public sealed record CreateReportCommand( ReportDto Report, HttpRequest Request) : IRequest<ReportDto>;

        // Update Report
        public sealed record UpdateReportCommand(ReportDto Report) : IRequest<ReportDto>;
        // Delete Report
        public sealed record DeleteReportCommand(int Id) : IRequest<bool>;

        // Upload Report to Microservices
        public sealed record UploadReportToMicroservicesCommand(IFormFile File, string FileName) : IRequest<bool>;
    }
}
