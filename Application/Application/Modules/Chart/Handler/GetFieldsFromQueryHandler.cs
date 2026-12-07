using Interfaces;
using MediatR;
using static Application.Modules.Chart.Queries.ChartQueries;

namespace Application.Modules.Chart.Handler
{
    public class GetFieldsFromQueryHandler(IChartConfig repo) : IRequestHandler<GetFieldsFromQuery, List<Dictionary<string, object>>>
    {
        private readonly IChartConfig _repo = repo;

        public async Task<List<Dictionary<string, object>>> Handle(GetFieldsFromQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetFields(request.QueryId);
        }
    }
}