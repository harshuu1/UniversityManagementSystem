using DTOs.DashboardProfiles;
using Entities.Models.DashboardProfile;
using MediatR;

namespace Application.Modules.DashboardProfile.Queries
{
    public class DashboardProfileQueries
    {
        // Get All DashboardProfiles
        public sealed record GetAllDashboardProfilesQuery() : IRequest<List<DashboardProfileModel>>;

        // Get DashboardProfile By Id
        public sealed record GetDashboardProfileByIdQuery(int Id) : IRequest<DashboardProfileDTO>;

        // Gets usage information for the given dashboard.
        public sealed record GetDashboardUsageQuery(int DashboardId) : IRequest<object>;
    }
}
