using DTOs.Kpi;
using Entities.Models.Kpi;
using MediatR;

namespace Application.Modules.Kpi.Commands
{
    public class KpiCommands
    {
        // Create Kpi
        public sealed record CreateKpiCommand(KpiDto Kpi) : IRequest<int>;
        // Update Kpi
        public sealed record UpdateKpiCommand(KpiDto Kpi) : IRequest<bool>;
        // Delete Kpi
        public sealed record DeleteKpiCommand(int Id) : IRequest<bool>;
    }
}