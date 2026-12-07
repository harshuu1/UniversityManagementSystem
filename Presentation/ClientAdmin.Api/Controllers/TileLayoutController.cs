using Application.Modules.TileLayout.Commands;
using Application.Modules.TileLayout.Queries;
using Entities.Models.DashboardProfile;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClientAdmin.Api.Controllers
{
    [Route("tile-layouts")]
    [ApiController]
    public class TileLayoutController(ISender sender) : ControllerBase
    {
        private readonly ISender _sender = sender;

        #region GET

        /// <summary>
        /// Returns all tile layouts for the specified dashboard profile.
        /// </summary>
        /// <param name="dashboardId">The ID of the dashboard profile.</param>
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetLayouts([FromQuery] int dashboardId)
        {
            return Ok(await _sender.Send(new TileLayoutQueries.GetLayoutsQuery(dashboardId)));
        }

        #endregion

        #region POST

        /// <summary>
        /// Saves or updates the positions of tiles in the layout.
        /// When <c>isPreview</c> is true, the layout is saved only for preview mode and does not overwrite the default layout.
        /// </summary>
        /// <param name="layoutList">List of tile layout records to save.</param>
        /// <param name="isPreview">Indicates whether the layout is for preview mode only.</param>
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> SaveLayout([FromBody] List<TileLayoutModel> layoutList, [FromQuery] bool isPreview = false)
        {
            await _sender.Send(new TileLayoutCommands.SaveTileLayoutCommand(layoutList, isPreview));
            return Ok();
        }

        /// <summary>
        /// Swaps the display order of two tiles within the layout.
        /// Used when tiles are rearranged in the UI.
        /// </summary>
        /// <param name="request">Request containing tile IDs and preview mode flag.</param>
        [Authorize]
        [HttpPost("/tile-layouts/reorder")]
        public async Task<IActionResult> SwapTileOrder([FromBody] SwapOrderRequestModel request)
        {
            var result = await _sender.Send(
                new TileLayoutCommands.SwapTileOrderCommand(
                    request.Tile1Id,
                    request.Tile2Id,
                    request.IsPreviewDashboard
                )
            );

            return Ok(new { message = "Tile order swapped successfully." });
        }

        #endregion

    }
}
