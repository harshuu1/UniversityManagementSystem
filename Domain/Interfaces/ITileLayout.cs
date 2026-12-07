using DTOs.TileLayout;
using Entities.Models.DashboardProfile;

namespace Interfaces
{
    public interface ITileLayout
    {
        Task<IEnumerable<TileLayoutGridDto>> GetLayouts(int dashboardId);
        Task SaveLayout(List<TileLayoutModel> layouts, bool isPreview);
        Task<bool> SwapOrder(int tileId1, int tileId2, bool isPreviewDashboard);

    }
}
