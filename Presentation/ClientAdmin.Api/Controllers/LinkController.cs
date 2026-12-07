using DTOs.Link;
using Entities.Models.Request;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Application.Modules.Link.Commands.LinkCommands;
using static Application.Modules.Link.Queries.LinkQueries;

namespace ClientAdmin.Api.Controllers
{
    [Authorize]
    [Route("links")]
    [ApiController]
    public class LinkController(ISender sender) : ControllerBase
    {

        #region MEMBER VARIABLES

        private readonly ISender _sender = sender;

        #endregion

        #region GET

        /// <summary>
        /// Retrieves all links from the system.
        /// </summary>
        /// <returns>A list of all available links.</returns>
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _sender.Send(new GetAllLinksQuery()));
        }

        /// <summary>
        /// Retrieves paginated and filtered link data (server-side pagination).
        /// </summary>
        /// <param name="request">The pagination and filter request parameters.</param>
        /// <returns>A paginated list of link records.</returns>
        [HttpPost]
        public async Task<IActionResult> Get([FromBody] Request request)
        {
            return Ok(await _sender.Send(new GetLinksQuery(request)));
        }

        /// <summary>
        /// Gets a link by its unique identifier.
        /// </summary>
        /// <param name="id">The unique ID of the link.</param>
        /// <returns>The link object if found; otherwise, a 404 Not Found response.</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _sender.Send(new GetLinkByIdQuery(id)));
        }

        /// <summary>
        /// Retrieves all dashboard links for a specific dashboard ID.
        /// </summary>
        /// <param name="dashboardId">The dashboard ID.</param>
        /// <returns>A collection of dashboard links.</returns>
        [HttpGet("/dashboards/{dashboardId}/links")]
        public async Task<IActionResult> GetDashboard(int dashboardId)
        {
            return Ok(await _sender.Send(new GetDashboardLinksQuery(dashboardId)));
        }

        /// <summary>
        /// Retrieves usage details for a specific link.
        /// </summary>
        /// <param name="id">The unique ID of the link.</param>
        /// <returns>A list of usage statistics for the link.</returns>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetUsage(int id)
        {
            return Ok(await _sender.Send(new GetLinkUsageQuery(id)));
        }

        #endregion

        #region POST & PUT

        /// <summary>
        /// Creates a new link.
        /// </summary>
        /// <param name="formLink">The link model containing details to create.</param>
        /// <returns>The ID of the newly created link.</returns>
        [HttpPost("/link")]
        public async Task<IActionResult> Create([FromBody] LinkDto formLink)
        {
            var id = await _sender.Send(new CreateLinkCommand(formLink));
            return Ok(id);
        }

        /// <summary>
        /// Updates an existing link by ID.
        /// </summary>
        /// <param name="formLink">The updated link model.</param>      
        /// <returns><c>true</c> if the update was successful; otherwise, <c>false</c>.</returns>
        [HttpPut]
        public async Task<bool> Update([FromBody] LinkDto formLink)
        {
            return await _sender.Send(new UpdateLinkCommand(formLink));
        }

        #endregion

        #region DELETE

        /// <summary>
        /// Deletes a link by its unique identifier.
        /// </summary>
        /// <param name="id">The ID of the link to delete.</param>
        /// <returns><c>true</c> if deletion was successful; otherwise, <c>false</c>.</returns>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(int id)
        {
            return await _sender.Send(new DeleteLinkCommand(id));
        }

        #endregion

    }
}
