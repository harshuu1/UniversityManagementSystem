using AutoMapper;
using Entities.Models.Chart;
using Interfaces;
using MediatR;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.Chart.Commands.ChartCommands;

namespace Application.Modules.Chart.Handler
{
    public class UpdateChartConfigurationHandler(IChartConfig repo, IMapper mapper) : IRequestHandler<UpdateChartConfigurationCommand, bool>
    {
        private readonly IChartConfig _repo = repo;
        private readonly IMapper _mapper = mapper;

        public async Task<bool> Handle(UpdateChartConfigurationCommand request, CancellationToken cancellationToken)
        {
            if (await _repo.IsChartConfigurationExistsAsync(request.Configuration.DisplayName, request.Configuration.ID))
            {
                throw new ValidationException(
                    $"Chart Configuration with name '{request.Configuration.DisplayName}' already exists."
                );
            }

            var Chart = _mapper.Map<ChartConfiguration>(request.Configuration);
            return await _repo.Update(Chart, request.SelectedFields);
        }
    }
}