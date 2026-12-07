using Interfaces;
using MediatR;
using static Application.Modules.Chart.Commands.ChartCommands;

namespace Application.Modules.Chart.Handler
{
    public class DeleteChartConfigurationHandler(IChartConfig repo) : IRequestHandler<DeleteChartConfigurationCommand, bool>
    {
        private readonly IChartConfig _repo = repo;

        public async Task<bool> Handle(DeleteChartConfigurationCommand request, CancellationToken cancellationToken)
        {
            return await _repo.Delete(request.Id);
        }
    }
}