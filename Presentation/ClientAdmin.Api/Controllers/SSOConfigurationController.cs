
using DTOs.SSOConfiguration;
using Entities.Models.Request;
using Entities.Models.SSOConfiguration;
using Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.Modules.SSOConfiguration.Commands;
using Application.Modules.SSOConfiguration.Queries;


namespace ClientAdmin.Api.Controllers
{

    [ApiController]
    [Route("ssoconfiguration")]
    public class SSOConfigurationController(ISender sender) : ControllerBase
    {
        #region MEMBER VARIABLES

        private readonly ISender _sender = sender;

        #endregion


        #region GET

        /// <summary>
        /// Retrieves all SSOs from the system.
        /// </summary>
        /// <returns>A list of all available SSOs.</returns>

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _sender.Send(new GetAllSSOConfigurationQuery()));
        }

        /// <summary>
        /// Gets a SSO by its unique identifier.
        /// </summary>
        /// <param name="id">The unique ID of the SSO.</param>
        /// <returns>The SSO object if found; otherwise, a 404 Not Found response.</returns>

        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _sender.Send(new GetSSOConfigurationByIdQuery(id)));
        }

        /// <summary>
        /// Retrieves paginated and filtered SSO data (server-side pagination).
        /// </summary>
        /// <param name="request">The pagination and filter request parameters.</param>
        /// <returns>A paginated list of SSO records.</returns>

        [Authorize]
        [HttpPost("/ssoconfigurations")]
        public async Task<IActionResult> Get([FromBody] Request request)
        {
            return Ok(await _sender.Send(new GetSSOConfigurationQuery(request)));
        }

        #endregion

        #region POST & PUT

        /// <summary>
        /// Creates a new SSO.
        /// </summary>
        /// <returns>The ID of the newly created SSO.</returns>

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] SSOConfigurationDto DTO)
        {
            var id = await _sender.Send(new CreateSSOConfigurationCommand(DTO));
            return Ok(id);
        }

        /// <summary>
        /// Updates an existing SSO by ID.
        /// </summary>    
        /// <returns><c>true</c> if the update was successful; otherwise, <c>false</c>.</returns>

        [Authorize]
        [HttpPut("{id}")]
        public async Task<bool> Update([FromForm] SSOConfigurationDto DTO)
        {
            return await _sender.Send(new UpdateSSOConfigurationCommand(DTO));
        }
        #endregion

        #region DELETE


        /// <summary>
        /// Deletes a SSO by its unique identifier.
        /// </summary>
        /// <returns><c>true</c> if deletion was successful; otherwise, <c>false</c>.</returns>

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<bool> Delete(int id)
        {
            return await _sender.Send(new DeleteSSOConfigurationCommand(id));
        }

        #endregion

      
    }
}



  