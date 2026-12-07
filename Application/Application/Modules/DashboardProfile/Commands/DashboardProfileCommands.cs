using DTOs.DashboardProfiles;
using MediatR;

namespace Application.Modules.DashboardProfile.Commands
{
    public class DashboardProfileCommands
    {
        // Create DashboardProfile
        public sealed record CreateDashboardProfileCommand(DashboardProfileDTO Profile) : IRequest<int>;

        // Update DashboardProfile
        public sealed record UpdateDashboardProfileCommand(DashboardProfileDTO Profile) : IRequest<bool>;

        // Delete DashboardProfile
        public sealed record DeleteDashboardProfileCommand(int Id) : IRequest<bool>;

    }
}
