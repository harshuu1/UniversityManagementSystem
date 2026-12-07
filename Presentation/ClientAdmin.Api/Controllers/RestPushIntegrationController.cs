using Application.Modules.RestPushIntegration.Queries;
using DTOs.RestPushIntegration;
using Entities.Models.Request;
using Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Application.Modules.EmailTemplate.Queries.EmailTemplateQueries;
using static Application.Modules.RestPushIntegration.Commands.RestPushIntegrationCommand;
using static Application.Modules.RestPushIntegration.Queries.RestPushIntegrationQuery;

namespace ClientAdmin.Api.Controllers
{
    [Route("/integrations/rest-push/header-configurations")]
    [Authorize]
    [ApiController]
    public class RestPushIntegrationController(IMediator mediator, IRestPushIntegration fields) : ControllerBase
    {
        #region Dependencies

        private readonly IRestPushIntegration _fields = fields;
        private readonly IMediator _mediator = mediator;

        #endregion

        #region REST Push Integration Header

        /// <summary>
        ///Get Header Configuration with filtering support
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetIntegrations(Request request)
        {
            return Ok(await _mediator.Send(new GetIntegrations(request)));
        }

        /// <summary>
        /// Gets Integration(Header Configuration) by ID.
        /// </summary>
        /// <param name="id">The unique ID of the Integration(Header Configuration).</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetIntegrationById(int id)
        {
            return Ok(await _mediator.Send(new GetIntegrationByIdQuery(id)));
        }

        /// <summary>
        /// Creates new REST Push Integration(Header Configuration).
        /// </summary>
        [HttpPost("/integrations/rest-push/header-configuration")]
        public async Task<IActionResult> CreateRestPushIntegration([FromBody] RestPushIntegrationDTO integration)
        {
            //return Ok(await _mediator.Send(new CreateRestPushIntegrationCommand(integration)));

            return Ok(new { id = await _mediator.Send(new CreateRestPushIntegrationCommand(integration)) });
        }

        /// <summary>
        /// Update existing REST Push Integration(Header Configuration).
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateIntegration([FromBody] RestPushIntegrationDTO integration)
        {
            return Ok(new { id = await _mediator.Send(new UpdateRestPushIntegrationCommand(integration)) });
        }

        /// <summary>
        /// Deletes Integration(Header Configuration) by ID.
        /// </summary>
        /// <param name="id">The unique ID of the Integration to delete.</param>
        [HttpDelete("{id}")]
        public async Task<bool> DeleteIntegration(int id)
        {
            return await _mediator.Send(new DeleteIntegrationCommand(id));
        }


        #endregion

        #region request parameter

        /// <summary>
        /// Get RequestParameter By HeaderID
        /// </summary>
        [HttpGet("/integrations/rest-push/header-configurations/{headerId}/request-parameters")]
        public async Task<IActionResult> GetRequestParametersByHeaderId(int headerId)
        {
            var result = await _mediator.Send(new RestPushIntegrationQuery.GetRequestParametersByHeaderIdQuery(headerId));
            return Ok(result);
        }

        /// <summary>
        /// Delete an RequestParameter by ID.
        /// </summary>
        /// <param name="id">The unique ID of the RequestParameter to delete.</param>
        [HttpDelete("/integrations/rest-push/header-configurations/request-parameters/{id}")]
        public async Task<bool> DeleteRequestParameter(int id)
        {
            return await _mediator.Send(new DeleteRequestParameterCommand(id));
        }

        /// <summary>
        /// Saves request parameter configuration for REST Push Integration
        /// </summary>
        [HttpPost("request-parameters")]
        public async Task<IActionResult> SaveRequestParameter([FromBody] RequestParameterDTO parameter)
        {
            return Ok(new { id = await _mediator.Send(new SaveRequestParameterCommand(parameter)) });
        }

        #endregion

        #region DetailConfiguration
        /// <summary>
        /// Save detail configuration and field mapping for REST Push Integration
        /// </summary>
        [AllowAnonymous]
        [HttpPost("/integrations/rest-push/detail-configurations")]
        public async Task<IActionResult> SaveDetailConfiguration([FromBody] RestPushIntegrationDetailDTO detail)
        {
            var result = await _mediator.Send(new SaveDetailConfigurationCommand(detail));
            return Ok(new { id = result });
        }

        /// <summary>
        /// Delete an DetailConfiguration by HeaderID.
        /// </summary>
        /// <param name="headerId">The unique HeaderID of the DetailConfiguration to delete.</param>        
        [HttpDelete("/integrations/rest-push/detail-configurations/header-configurations/{headerId}")]
        public async Task<bool> DeleteDetailConfigurationByHeader(int headerId)
        {
            return await _mediator.Send(new DeleteDetailConfigurationByHeaderCommand(headerId));
        }

        /// <summary>
        /// Delete an DetailConfiguration by HeaderID.
        /// </summary>
        /// <param name="headerId">The unique HeaderID of the DetailConfiguration to delete.</param>        
        [HttpDelete("/integrations/rest-push/headerdetail-configurations/header-configurations/{headerId}")]
        public async Task<bool> DeleteHeaderDetailConfigurationByHeader(int headerId)
        {
            return await _mediator.Send(new DeleteHeaderDetailConfigurationByHeaderIdCommand(headerId));
        }

        /// <summary>
        /// Delete DetailConfiguration by ID.
        /// </summary>
        /// <param name="id">The unique ID of the DetailConfiguration to delete.</param>
        [HttpDelete("/integrations/rest-push/detail-configurations/{id}")]
        public async Task<bool> DeleteDetailConfiguration(int id)
        {
            return await _mediator.Send(new DeleteDetailConfigurationCommand(id));
        }

        /// <summary>
        /// Get REST Push Integration framework details(Detail Configuration) with filtering support By headerID
        /// </summary>       
        [HttpPost("/integrations/rest-push/detail-configurations/{id}")]
        public async Task<IActionResult> GetDetailConfiguration([FromBody] Request request, int? id, [FromQuery] int? detailTableId = null, [FromQuery] int? detailQueryId = null)
        {
            return Ok(await _mediator.Send(
                new GetDetailConfigurationQuery(request, id, detailTableId, detailQueryId)
            ));
        }

        /// <summary>
        /// Gets DetailTable  by HeaderTableID.
        /// </summary>
        /// <param name="tableId">The unique TableID.</param>
        [AllowAnonymous]
        [HttpGet("detail-tables/{tableId}")]
        public async Task<IActionResult> GetDetailTable(int tableId)
        {
            var result = await _mediator.Send(new GetDetailTableQuery(tableId));
            return Ok(result);
        }

        /// <summary>
        /// Gets Detail Configuration by HeaderID.
        /// </summary>
        /// <param name="headerId">The unique TableID.</param>
        [Authorize]
        [HttpGet("/integrations/rest-push/detail-configurations/{headerId}")]
        public async Task<IActionResult> GetDetailById(int headerId)
        {
            return Ok(await _mediator.Send(new GetDetailByHeaderIdQuery(headerId)));
        }

        /// <summary>
        /// Get Header and Detail configuration by HeaderID.
        /// </summary>
        /// <param name="headerId">The unique TableID.</param>
        [Authorize]
        [HttpGet("/integrations/rest-push/headerdetail-configurations/{headerId}")]
        public async Task<IActionResult> GetHeaderWithDetailsByHeaderId(int headerId)
        {
            return Ok(await _mediator.Send(new GetHeaderWithDetailsByHeaderIdQuery(headerId)));
        }

        #endregion

        #region Entity and Query Related Methods

        /// <summary>
        /// Get TableId from Header.
        /// </summary>
        /// <param name="id">The unique ID of the Entity/Table.</param>
        [AllowAnonymous]
        [HttpGet("{id}/entities")]
        public async Task<IActionResult> GetTableIdFromHeader(int id)
        {
            return Ok(await _mediator.Send(new GetTableIdFromHeaderQuery(id)));
        }
        /// <summary>
        /// Get fields by TableID.
        /// </summary>
        /// <param name="tableId">The unique ID of the table/entity.</param>
        [AllowAnonymous]
        [HttpGet("table-fields/{tableId}")]
        public async Task<IActionResult> GetFieldsByTableIdAsync(int tableId)
        {
            var result = await _mediator.Send(new RestPushIntegrationQuery.GetFieldsByTableIdQuery(tableId));
            return Ok(result);
        }

        /// <summary>
        /// Get JsonKey By HeaderID.
        /// </summary>
        [AllowAnonymous]
        [HttpGet("{headerId}/json-keys")]  
        public async Task<IActionResult> GetJsonKeys(int headerId,[FromQuery] string? mode,[FromQuery] string? parentKey)
        {
            var result = await _mediator.Send(new GetJsonKeysByHeaderIdQuery(headerId, mode, parentKey));
            return Ok(result);
        }

        /// <summary>
        /// Get All Query By Query Type
        /// </summary>
        [AllowAnonymous]
        [HttpGet("query-type")]
        public async Task<IActionResult> GetByQueryTypeName()
        {
            var result = await _mediator.Send(new GetByQueryTypeNameQuery());
            return Ok(result);
        }

        /// <summary>
        /// Get fields from query
        /// </summary>
        [AllowAnonymous]
        [HttpGet("query-fields")]
        public async Task<IActionResult> GetFieldsFromQuery(int queryId, [FromQuery] bool isEmailTemplate = false)
        {
            return await _mediator.Send(new GetFieldsFromQuery(queryId, isEmailTemplate));
        }

        /// <summary>
        /// Get DetailQuery by ParantID.
        /// </summary>
        /// <param name="queryId">The unique ID of the Predefined Query/entity.</param>
        [AllowAnonymous]
        [HttpGet("detail-query/{queryId}")]
        public async Task<IActionResult> GetDetailQuery(int queryId)
        {
            return await _mediator.Send(new GetDetailQuery(queryId));
        }


        #endregion

        #region Task Status

        /// <summary>
        /// Gets all  Task Status list.
        /// </summary>
        [HttpPost("task-status/{integrationId}/{integrationType}")]
        public async Task<IActionResult> GetTaskStatus(int integrationId,int integrationType,[FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetTaskStatusPagedQuery(request, integrationId, integrationType)));
        }


        #endregion
    }
}
