namespace Entities.Models.DashboardProfile
{
    /// Represents a request to swap the display order of two tiles
    public class SwapOrderRequestModel
    {
        /// Gets or sets the ID of the first tile whose order is to be swapped.
        public int Tile1Id { get; set; }

        /// Gets or sets the ID of the second tile whose order is to be swapped.
        public int Tile2Id { get; set; }

        /// Indicates whether the swap operation applies to the preview dashboard
        public bool IsPreviewDashboard { get; set; }
    }
}
