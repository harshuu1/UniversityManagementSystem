using Entities.Models.Chart;
using Interfaces;
using MediatR;
using static Application.Modules.Chart.Queries.ChartQueries;

namespace Application.Modules.Chart.Handler
{
    public class GetAllChartsHandler(IChartConfig repo) : IRequestHandler<GetAllChartsQuery, IEnumerable<ChartModel>>
    {
        private readonly IChartConfig _repo = repo;

        public async Task<IEnumerable<ChartModel>> Handle(GetAllChartsQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetAll();
        }
    }
}