using DTOs.Chart;
using Entities.Models.Chart;
using Interfaces;
using MediatR;
using static Application.Modules.Chart.Queries.ChartQueries;

namespace Application.Modules.Chart.Handler
{
    public class GetChartConfigurationByIdHandler(IChartConfig repo) : IRequestHandler<GetChartConfigurationByIdQuery, ChartConfigrationDto?>
    {
        private readonly IChartConfig _repo = repo;

        public async Task<ChartConfigrationDto?> Handle(GetChartConfigurationByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetById(request.Id);
        }
    }
}