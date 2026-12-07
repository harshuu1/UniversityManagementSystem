using DTOs.DashboardProfiles;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Application.Modules.DashboardProfile.Commands.DashboardProfileCommands;
using static Application.Modules.DashboardProfile.Queries.DashboardProfileQueries;

namespace ClientAdmin.Api.Controllers
{
    [Authorize]
    [Route("dashboard-profiles")]
    [ApiController]
    public class DashboardProfileController(ISender sender) : ControllerBase
    {
        #region MEMBER VARIABLES

        private readonly ISender _sender = sender;

        #endregion

        #region GET

        /// <summary>
        /// Gets all dashboard profiles.
        /// </summary>
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _sender.Send(new GetAllDashboardProfilesQuery()));
        }

        /// <summary>
        /// Gets a dashboard profile by ID.
        /// </summary>
        /// <param name="id">The ID of the dashboard profile.</param>
        [AllowAnonymous]
        [HttpGet("/dashboard-profile/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _sender.Send(new GetDashboardProfileByIdQuery(id)));
        }

        /// <summary>
        /// Gets dashboard usage summary.
        /// </summary>
        /// <param name="dashboardId">The ID of the dashboard profile.</param>
        [HttpGet("{dashboardId}/usage")]
        public async Task<IActionResult> GetDashboardUsage(int dashboardId)
        {
            return Ok(await _sender.Send(new GetDashboardUsageQuery(dashboardId)));
        }

        #endregion

        #region POST & PUT

        /// <summary>
        /// Creates a new dashboard profile.
        /// </summary>
        /// <param name="profile">The dashboard profile object to create.</param>
        [HttpPost("/dashboard-profile")]
        public async Task<IActionResult> Create([FromBody] DashboardProfileDTO profile)
        {
            return Ok(await _sender.Send(new CreateDashboardProfileCommand(profile)));
        }

        /// <summary>
        /// Updates an existing dashboard profile.
        /// </summary>
        /// <param name="profile">The updated dashboard profile object.</param>
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] DashboardProfileDTO profile)
        {
            return Ok(await _sender.Send(new UpdateDashboardProfileCommand(profile)));
        }

        #endregion

        #region DELETE

        /// <summary>
        /// Deletes a dashboard profile by ID and returns true if the delete operation succeeded.
        /// </summary>
        /// <param name="id">The ID of the dashboard profile to delete.</param>
        [HttpDelete("/dashboard-profile/{id}")]
        public async Task<bool> Delete(int id)
        {
            return await _sender.Send(new DeleteDashboardProfileCommand(id));
        }

        #endregion

    }
}
