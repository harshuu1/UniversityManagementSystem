using ClientAdmin.Models.ExcelReportConfiguration;
using MediatR;

namespace Application.Modules.ExcelReportConfig.Commands
{
    public class ExcelReportConfigCommand
    {
        // Create
        public sealed record CreateExcelReportConfigCommand(ExcelReportConfigDto Config) : IRequest<int>;

        // Update
        public sealed record UpdateExcelReportConfigCommand(ExcelReportConfigDto Config) : IRequest<bool>;

        // Delete
        public sealed record DeleteExcelReportConfigCommand(int Id) : IRequest<bool>;
    }
}
