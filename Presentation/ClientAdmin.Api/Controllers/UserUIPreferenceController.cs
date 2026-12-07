using Application.Modules.UserUIPreference.Commands;
using Application.Modules.UserUIPreference.Queries;
using Entities.Models.UI;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClientAdmin.Api.Controllers
{
    [Route("ui-preferences")]
    [ApiController]
    [Authorize]
    public class UserUIPreferenceController(ISender sender) : ControllerBase
    {
        private readonly ISender _sender = sender;

        [HttpGet]
        public async Task<IActionResult> GetPreferences()
        {
            var result = await _sender.Send(new GetUserUIPreferenceQuery());
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> SavePreferences([FromBody] UserUIPreferenceModel model)
        {
            if (model == null)
                return BadRequest(new { message = "UI preference payload is required." });

            var saved = await _sender.Send(new SaveUserUIPreferenceCommand(model));
            return Ok(saved);
        }
    }
}
