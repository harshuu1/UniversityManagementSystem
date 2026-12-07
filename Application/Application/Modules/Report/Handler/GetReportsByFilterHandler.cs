
using Entities.Models.Response;
using Interfaces;
using MediatR;
using static Application.Modules.Report.Queries.ReportQueries;

namespace Application.Modules.Report.Handler
{
    public class GetReportsByFilterHandler(IReport repository) : IRequestHandler<GetReportsByFilterQuery, Response>
    {
        private readonly IReport _repository = repository;

        public async Task<Response> Handle(GetReportsByFilterQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetPagedListAsync(request.Request);
             
        }
    }
}