using Entities.Models.DashboardProfile;
using DTOs.TileLayout;
using MediatR;

namespace Application.Modules.TileLayout.Queries
{
    public class TileLayoutQueries
    {
        // Get Layouts Query
        public sealed record GetLayoutsQuery(int DashboardId) : IRequest<List<TileLayoutGridDto>>;
    }
}
