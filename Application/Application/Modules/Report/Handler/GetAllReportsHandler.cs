using AutoMapper;
using DTOs.Report;
using Entities.Models.Report;
using Interfaces;
using MediatR;
using Services;
using static Application.Modules.Report.Queries.ReportQueries;

namespace Application.Modules.Report.Handler
{
    public class GetAllReportsHandler(IReport repository) : IRequestHandler<GetAllReportsQuery, IEnumerable<ReportsByTypeQueryDto>>
    {
        private readonly IReport _repository = repository;


        async Task<IEnumerable<ReportsByTypeQueryDto>> IRequestHandler<GetAllReportsQuery, IEnumerable<ReportsByTypeQueryDto>>.Handle(GetAllReportsQuery request, CancellationToken cancellationToken)
        {
            var reports = await _repository.GetAll(request.flag);
            return reports;
        }
    }
}
