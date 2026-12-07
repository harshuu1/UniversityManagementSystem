using DTOs.AppSetting;
using Entities.Models.Request;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Application.Modules.AppSetting.Commands.AppSettingCommands;
using static Application.Modules.AppSetting.Queries.AppSettingQueries;

namespace ClientAdmin.Api.Controllers
{
    [Authorize]
    [Route("app-settings")]
    [ApiController]
    public class AppSettingController(ISender sender) : ControllerBase
    {

        #region MEMBER VARIABLES

        private readonly ISender _sender = sender;

        #endregion

        #region GET

        /// <summary>
        /// Gets AppSetting by ID.
        /// </summary>
        /// <param name="id">The unique ID of the AppSetting.</param>
    
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _sender.Send(new GetAppSettingByIdQuery(id)));
        }

        #endregion

        #region POST & PUT

        /// <summary>
        /// Get All AppSettings Server Side Pagination.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetAll([FromBody] Request request)
        {
            return Ok(await _sender.Send(new GetAppSettingsQuery(request)));
        }

        /// <summary>
        /// Creates a new AppSetting.
        /// </summary>
        [HttpPost("/app-setting")]
        public async Task<IActionResult> Create([FromBody] AppSettingDTO appSetting)
        {
            return Ok(await _sender.Send(new CreateAppSettingCommand(appSetting)));
        }

        /// <summary>
        /// Updates an AppSetting by ID.
        /// </summary>
        [HttpPut]
        public async Task<bool> Update([FromBody] AppSettingDTO appSetting)
        {
            return await _sender.Send(new UpdateAppSettingCommand(appSetting));
        }

        #endregion

        #region DELETE

        /// <summary>
        /// Deletes an AppSetting by ID.
        /// </summary>
        /// <param name="id">The unique ID of the AppSetting to delete.</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(int id)
        {
            return await _sender.Send(new DeleteAppSettingCommand(id));
        }

        #endregion
       
    }
}