using Entities.Models.DashboardProfile;
using MediatR;

namespace Application.Modules.TileLayout.Commands
{
    public class TileLayoutCommands
    {
        // Save TileLayout
        public sealed record SaveTileLayoutCommand(List<TileLayoutModel> LayoutList, bool IsPreview) : IRequest<Unit>;

        // Swap Tile Order
        public sealed record SwapTileOrderCommand(int Tile1Id, int Tile2Id, bool IsPreviewDashboard) : IRequest<bool>;
    }
}
