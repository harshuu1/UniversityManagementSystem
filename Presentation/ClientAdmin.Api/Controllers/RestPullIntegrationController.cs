using DTOs.RestPullIntegration;
using Entities.Models.Request;
using Entities.Models.RestPullIntegration;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Application.Modules.RestPullIntegration.Commands.RestPullIntegrationCommands;
using static Application.Modules.RestPullIntegration.Queries.RestPullIntegrationQueries;

namespace ClientAdmin.Api.Controllers
{
    [Authorize]
    [Route("integrations/rest-pull/header-configurations")]
    [ApiController]
    public class RestPullIntegrationController(IMediator mediator) : ControllerBase
    {
        #region Dependencies

        private readonly IMediator _mediator = mediator;

        #endregion Dependencies

        #region ================= HEADER CONFIGURATION  =================

        #region GET

        /// <summary>
        /// Retrieves all configured REST Pull Integration headers
        /// </summary>

        [HttpGet]
        public async Task<IActionResult> GetAllIntegrations()
        {
            return Ok(await _mediator.Send(new GetAllRestPullIntegrationsQuery()));
        }

        /// <summary>
        /// Retrieves a specific REST Pull Integration configuration by its unique identifier
        /// </summary>

        [HttpGet("{id}")]
        public async Task<IActionResult> GetIntegrationById(int id)
        {
            return Ok(await _mediator.Send(new GetRestPullIntegrationByIdQuery(id)));
        }

        #endregion GET

        #region POST & PUT

        /// <summary>
        /// Retrieves REST Pull Integration configurations with filtering and pagination support
        /// </summary>

        [HttpPost]
        public async Task<IActionResult> GetIntegrations([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetRestPullIntegrationsQuery(request)));
        }

        /// <summary>
        /// Creates a new REST Pull Integration configuration
        /// </summary>

        [HttpPost("/integrations/rest-pull/header-configuration")]
        public async Task<IActionResult> CreateIntegration([FromBody] RestPullIntegrationHeaderDto integration)
        {
            return Ok(new { id = await _mediator.Send(new CreateRestPullIntegrationCommand(integration)) });
        }

        /// <summary>
        /// Updates an existing REST Pull Integration configuration
        /// </summary>

        [HttpPut]
        public async Task<IActionResult> UpdateIntegration([FromBody] RestPullIntegrationHeaderDto integration)
        {
            return Ok(new { id = await _mediator.Send(new UpdateRestPullIntegrationCommand(integration)) });
        }

        #endregion POST & PUT

        #region DELETE

        /// <summary>
        /// Deletes a REST Pull Integration configuration by its unique identifier
        /// </summary>

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteIntegration(int id)
        {
            return Ok(await _mediator.Send(new DeleteRestPullIntegrationCommand(id)));
        }

        #endregion DELETE

        #endregion ================= HEADER CONFIGURATION  =================

        #region ================= DETAIL CONFIGURATION =================

        #region GET

        /// <summary>
        /// Retrieves detail table configuration for a specific table identifier
        /// </summary>

        [HttpGet("detail-tables/{id}")]
        public async Task<IActionResult> GetDetailTable(int id)
        {
            return Ok(await _mediator.Send(new GetRestPullDetailTableQuery(id)));
        }

        /// <summary>
        /// Retrieves detail configuration 
        /// </summary>

        [HttpGet("/integrations/rest-pull/detail-configurations/{headerId}")]
        public async Task<IActionResult> GetDetailById(int headerId)
        {
            return Ok(await _mediator.Send(new GetDetailByIdQuery(headerId)));
        }

        #endregion GET

        #region POST & PUT

        /// <summary>
        /// Retrieves REST Pull Integration framework details with filtering support
        /// </summary>

        [HttpPost("/integrations/rest-pull/detail-configurations/{id}")]
        public async Task<IActionResult> GetRestPullIntegrationFrameworkDetails([FromBody] Request request, int? id, [FromQuery] int? detailTableId = null)
        {
            return Ok(await _mediator.Send(new GetRestPullIntegrationFrameworkDetailsQuery(request, id, detailTableId)));
        }

        /// <summary>
        /// Saves detail configuration and field mapping for REST Pull Integration
        /// </summary>

        [HttpPost("/integrations/rest-pull/detail-configurations")]
        public async Task<IActionResult> SaveDetail([FromBody] RestPullIntegrationDetailDto detail)
        {
            var result = await _mediator.Send(new SaveRestPullIntegrationDetailCommand(detail));
            return Ok(new { id = result });
        }

        #endregion POST & PUT

        #region DELETE

        /// <summary>
        /// Deletes a specific REST Pull Integration framework detail by its unique identifier
        /// </summary>

        [HttpDelete("/integrations/rest-pull/detail-configurations/{id}")]
        public async Task<IActionResult> DeleteRestPullIntegrationFrameworkDetail(int id)
        {
            var result = await _mediator.Send(new DeleteRestPullIntegrationFrameworkDetailCommand(id));
            return Ok();
        }

        /// <summary>
        /// Deletes all REST Pull Integration framework details associated with a specific header
        /// </summary>

        [HttpDelete("/integrations/rest-pull/detail-configurations/header-configurations/{headerId}")]
        public async Task<IActionResult> DeleteRestPullIntegrationFrameworkDetailByHeaderId(int headerId)
        {
            var result = await _mediator.Send(new DeleteRestPullIntegrationFrameworkDetailByHeaderIdCommand(headerId));
            return Ok();
        }

        #endregion DELETE

        #endregion ================= DETAIL CONFIGURATION =================

        #region ================= REQUEST PARAMETERS CONFIGURATION =================

        #region GET

        /// <summary>
        /// Retrieves all request parameters associated with a specific integration header
        /// </summary>

        [HttpGet("{headerId}/request-parameters")]
        public async Task<IActionResult> GetRequestParametersByHeaderId(int headerId)
        {
            return Ok(await _mediator.Send(new GetRequestParametersByHeaderIdQuery(headerId)));
        }

        #endregion GET

        #region POST & PUT

        /// <summary>
        /// Saves request parameter configuration for REST Pull Integration
        /// </summary>

        [HttpPost("request-parameters")]
        public async Task<IActionResult> SaveRequestParameter([FromBody] RequestParameterDto parameter)
        {
            return Ok(new { id = await _mediator.Send(new SaveRestPullRequestParameterCommand(parameter)) });
        }

        #endregion POST & PUT

        #region DELETE

        /// <summary>
        /// Deletes all request parameters associated with a specific integration header
        /// </summary>

        [HttpDelete("request-parameters/{headerId}")]
        public async Task<IActionResult> DeleteRequestParametersByHeaderId(int headerId)
        {
            var result = await _mediator.Send(new DeleteRequestParametersByHeaderIdCommand(headerId));
            return Ok(result);
        }

        #endregion DELETE

        #endregion ================= REQUEST PARAMETERS CONFIGURATION =================

        #region ================= RESPONSE & FIELD OPERATIONS =================

        #region GET

        /// <summary>
        /// Retrieves the REST Pull Response content for a specific integration header
        /// </summary>

        [HttpGet("rest-pull-responses/{headerId}")]
        public async Task<IActionResult> GetRestPullResponse(int headerId)
        {
            return Ok(await _mediator.Send(new GetRestPullResponseQuery(headerId)));
        }

        /// <summary>
        /// Retrieves all field definitions for a specific database table
        /// </summary>
        [AllowAnonymous]
        [HttpGet("header-fields/{tableId}")]
        public async Task<IActionResult> GetFieldsByTableName(int tableId)
        {
            return Ok(await _mediator.Send(new GetFieldsByTableIdQuery(tableId)));
        }

        /// <summary>
        /// Retrieves dynamic response fields extracted from REST API responses for a specific table
        /// </summary>[HttpGet("response-fields/{tableId}")]
        [AllowAnonymous]
        [HttpGet("response-fields/{tableId}")]
        public async Task<IActionResult> GetResponseFields(int tableId, [FromQuery] string? mode, [FromQuery] string? parentKey)
        {
            var result = await _mediator.Send(new GetRestResponseFieldsByTableIdQuery(tableId, mode, parentKey));
            return Ok(result);
        }

        /// <summary>
        /// Retrieves the table identifier associated with a specific integration header
        /// </summary>

        [HttpGet("{id}/entities")]
        public async Task<IActionResult> GetTableIdFromHeader(int id)
        {
            return Ok(await _mediator.Send(new GetTableIdFromHeaderQuery(id)));
        }

        #endregion GET

        #endregion ================= RESPONSE & FIELD OPERATIONS =================

        #region ================= AUTHENTICATION VALIDATION =================

        /// <summary>
        /// Validates authentication configuration for REST Pull Integration
        /// </summary>

        [HttpPost("validate-authentication")]
        public async Task<IActionResult> ValidateAuthentication([FromBody] RestPullIntegrationHeaderModel request)
        {
            var result = await _mediator.Send(new ValidateAuthenticationQuery(request));
            return result;
        }

        #endregion ================= AUTHENTICATION VALIDATION =================

        #region  =================Download jsonfile =================

        /// <summary>
        /// Download JSON template for REST Pull or REST Push integration
        /// </summary>
       
        /// <param name="id">Integration Header ID</param>
         /// <param name="isPush">True if this is for a REST Push template; false for REST Pull.</param>

        [HttpGet("json-template/{id}/download")]
        public async Task<IActionResult> DownloadJsonTemplate(int id,[FromQuery] bool isPush = false)
        {
            return await _mediator.Send(new DownloadJsonTemplateQuery(id, isPush));
        }



        #endregion

        
    }
}
