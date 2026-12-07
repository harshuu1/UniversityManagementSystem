using Application.Modules.Integration.Commands;
using DTOs.Integration;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClientAdmin.Api.Controllers
{
    [Route("integration")]
    [ApiController]
    public class IntegartionController(ISender sender) : ControllerBase
    {

        #region MEMBER VARIABLES

        private readonly ISender _sender = sender;

        #endregion
    
        [Authorize]
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] IntegrationDTO integration)
        {
            var result = await _sender.Send(new CreateIntegrationCommand(integration));
            return Ok(result);
        }

        //[Authorize]
        [AllowAnonymous]
        [HttpPost("noauth/create")]
        public async Task<IActionResult> CreateNoOath([FromBody] IntegrationDTO integration)
        {
            var result = await _sender.Send(new CreateIntegrationCommand(integration));
            return Ok(result);
        }

        [Authorize]
        [HttpPost("parameter/create-hearder")]
        public async Task<IActionResult> UpdateHeader([FromHeader] int id,
        [FromBody] IntegrationDTO integration)
        {
            var result = await _sender.Send(new UpdateIntegrationCommand(id,integration));
            return Ok(result);
        }

        [Authorize]
        [HttpPost("parameter/create-query")]
        public async Task<IActionResult> UpdateQuery([FromQuery] int id,
        [FromBody] IntegrationDTO integration)
        {
            var result = await _sender.Send(new UpdateIntegrationCommand(id,integration));
            return Ok(result);
        }
    }

}
