using Interfaces;
using MediatR;
using static Application.Modules.Chart.Queries.ChartQueries;

namespace Application.Modules.Chart.Handler
{
    public class GetChartUsageHandler(IChartConfig repo) : IRequestHandler<GetChartUsageQuery, List<Dictionary<string, object>>>
    {
        private readonly IChartConfig _repo = repo;

        public async Task<List<Dictionary<string, object>>> Handle(GetChartUsageQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetUsage(request.ChartConfigurationId);
        }
    }
}