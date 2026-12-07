using Application.Modules.SSOConfiguration.Commands;
using Application.Modules.SSOConfiguration.Queries;
using DTOs.SSOSettings;
using Entities.Models.Request;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Application.Modules.SSOSettings.Commands.SSOSettingsCommands;
using static Application.Modules.SSOSettings.Queries.SSOSettingsQueries;

namespace ClientAdmin.Api.Controllers
{
    [ApiController]
    [Route("ssosetting")]
    public class SSOSettingsController(IMediator mediator) : ControllerBase
    {
        #region MEMBER VARIABLES

        private readonly IMediator _mediator = mediator;

        #endregion

        #region GET

        /// <summary>
        /// Gets a SSOSettings by its unique identifier.
        /// </summary>
        /// <param name="id">The unique ID of the SSOSetting.</param>
        /// <returns>The SSOSetting object if found; otherwise, a 404 Not Found response.</returns>

        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
            => Ok(await _mediator.Send(new GetSSOSettingsByIdQuery(id)));

        /// <summary>
        /// Retrieves all SSOSettings from the system.
        /// </summary>
        /// <returns>A list of all available SSOSettings.</returns>

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllSSOSettingsQuery()));
        }

        /// <summary>
        /// Retrieves paginated and filtered SSOSettings data (server-side pagination).
        /// </summary>
        /// <param name="request">The pagination and filter request parameters.</param>
        /// <returns>A paginated list of SSOSettings records.</returns>

        [Authorize]
        [HttpPost("/ssosettings")]
        public async Task<IActionResult> Get([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetSSOSettingsQuery(request)));
        }

        #endregion

        #region POST & PUT

        /// <summary>
        /// Creates a new SSOSetting.
        /// </summary>
        /// <returns>The ID of the newly created SSOSetting.</returns>

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] SSOSettingsDto dto)
        {
            var id = await _mediator.Send(new CreateSSOSettingsCommand(dto));
            return Ok(id);
        }

        /// <summary>
        /// Updates an existing SSOSetting by ID.
        /// </summary>    
        /// <returns><c>true</c> if the update was successful; otherwise, <c>false</c>.</returns>

        [Authorize]
        [HttpPut("{id}")]
        public async Task<bool> Update([FromForm] SSOSettingsDto dto)
        {
            return await _mediator.Send(new UpdateSSOSettingsCommand(dto));
        }

        #endregion

    }
}
