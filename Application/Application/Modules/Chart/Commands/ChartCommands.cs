using DTOs.Chart;
using Entities.Models.Chart;
using MediatR;

namespace Application.Modules.Chart.Commands
{
    public class ChartCommands
    {
        // Create Chart Configuration
        public sealed record CreateChartConfigurationCommand(ChartConfigrationDto Configuration, List<string> SelectedFields) : IRequest<int>;
        // Update Chart Configuration
        public sealed record UpdateChartConfigurationCommand(ChartConfigrationDto Configuration, List<string> SelectedFields) : IRequest<bool>;
        // Delete Chart Configuration
        public sealed record DeleteChartConfigurationCommand(int Id) : IRequest<bool>;
    }
}