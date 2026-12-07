using DTOs.Report;
using Entities.Models.AppSetting;
using Entities.Models.Report;
using Interfaces;
using MediatR;
using static Application.Modules.Report.Queries.ReportQueries;

namespace Application.Modules.Report.Handler
{
    public class GetReportByIdHandler(IReport repository) : IRequestHandler<GetReportByIdQuery, ReportDto?>
    {
        private readonly IReport _repository = repository;

        public async Task<ReportDto?> Handle(GetReportByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetById(request.Id);
        }
    }
}
