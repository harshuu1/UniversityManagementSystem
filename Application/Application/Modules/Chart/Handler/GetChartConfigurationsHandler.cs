using Entities.Models.Response;
using Interfaces;
using MediatR;
using static Application.Modules.Chart.Queries.ChartQueries;

namespace Application.Modules.Chart.Handler
{
    public class GetChartConfigurationsHandler(IChartConfig repo) : IRequestHandler<GetChartConfigurationsQuery, Response>
    {
        private readonly IChartConfig _repo = repo;

        public async Task<Response> Handle(GetChartConfigurationsQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetPagedListAsync(request.PagingRequest);
        }
    }
}