using ClientAdmin.Models.ExcelReportConfiguration;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.ExcelReportConfig.Queries
{
    public class ExcelReportConfigQueries
    {
        public sealed record GetAllExcelReportConfigsQuery() : IRequest<List<ExcelReportConfigDto>>;
        public sealed record GetExcelReportConfigByIdQuery(int Id) : IRequest<ExcelReportConfigDto?>;
        public sealed record GetExcelReportConfigsQuery(Request Request) : IRequest<Response>;

    }
}
