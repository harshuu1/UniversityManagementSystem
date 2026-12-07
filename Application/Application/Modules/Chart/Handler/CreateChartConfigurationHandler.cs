using AutoMapper;
using Entities.Models.Chart;
using Entities.Models.ResourceString;
using Interfaces;
using MediatR;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.Chart.Commands.ChartCommands;

namespace Application.Modules.Chart.Handler
{
    public class CreateChartConfigurationHandler(IChartConfig repo, IMapper mapper) : IRequestHandler<CreateChartConfigurationCommand, int>
    {
        private readonly IChartConfig _repo = repo;
        private readonly IMapper _mapper = mapper;

        public async Task<int> Handle(CreateChartConfigurationCommand request, CancellationToken cancellationToken)
        {
            if (await _repo.IsChartConfigurationExistsAsync(request.Configuration.DisplayName, 0))
            {
                throw new ValidationException(
                    $"Chart Configuration with name '{request.Configuration.DisplayName}' already exists."
                );
            }

            var Chart = _mapper.Map<ChartConfiguration>(request.Configuration);
            return await _repo.Create(Chart, request.SelectedFields);
        }
    }
}