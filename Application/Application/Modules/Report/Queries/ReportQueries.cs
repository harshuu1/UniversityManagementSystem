using DTOs.Report;
using Entities.Models.Report;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Modules.Report.Queries
{
    public class ReportQueries
    {
        // Get Report By ReportType
        public sealed record GetAllReportsQuery(bool? flag = false) : IRequest<IEnumerable<ReportsByTypeQueryDto>>;
        // Get Report By Id
        public sealed record GetReportByIdQuery(int Id) : IRequest<ReportDto?>;
        // Get All Reports (Server Side Pagination) 
        public sealed record GetReportsByFilterQuery(Request Request) : IRequest<Response>;
    }
}
