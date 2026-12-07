using Application.Modules.FileIntegration.Commands;
using Application.Modules.FileIntegration.Queries;
using DTOs.FileIntegrations;
using Entities.Models.Request;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Entities.Models.FileIntegration.FileIntegrationHeaderModel;

namespace ClientAdmin.Api.Controllers
{
    [Authorize]
    [Route("integrations/files")]
    [ApiController]
    public class FileIntegrationController(IMediator _mediator) : ControllerBase
    {
        //#region Dependencies
        //private readonly IMediator _mediator = mediator;
        //#endregion

        #region GET

        /// <summary>
        /// GetAll for Header
        /// </summary>
        [HttpGet("header-configurations")]
        public async Task<IActionResult> GetAll()
        {
            var configs = await _mediator.Send(new GetAllHeaderConfigurationsQuery());
            return Ok(configs);
        }

        /// <summary>
        /// Get Header by ID.
        /// </summary>
        // ================= GET BY ID ==================
        [HttpGet("header-configurations/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var config = await _mediator.Send(new GetHeaderConfigurationByIdQuery(id));
            return Ok(config);
        }

        /// <summary>
        /// Get Direction
        /// </summary>
        // ================= INTEGRATION DIRECTIONS ==================
        [HttpGet("directions")]
        public async Task<IActionResult> GetIntegrationDirections()
        {
            var result = await _mediator.Send(new GetIntegrationDirectionsQuery());
            return Ok(result);
        }

        // ================= GET SETTINGS ==================

        /// <summary>
        /// GetAll Details
        /// </summary>
        [HttpGet("detail-configurations")]
        public async Task<IActionResult> GetAllDetails()
        {
            var result = await _mediator.Send(new GetAllDetailConfigurationsQuery());
            return Ok(result);
        }

        /// <summary>
        /// Gets Detail by ID.
        /// </summary>
        [HttpGet("detail-configurations/{id}")]
        public async Task<IActionResult> GetDetailById(int id)
        {
            var result = await _mediator.Send(new GetDetailConfigurationByIdQuery(id));
            return Ok(result);
        }

        /// <summary>
        /// Get Id for Count
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetDetailFileIntegrationUsage(int id)
        {
            var usage = await _mediator.Send(new GetDetailFileIntegrationUsageQuery(id));
            return Ok(usage);
        }

        #endregion GET

        #region POST

        /// <summary>
        /// Creates a new Header-Configuration.
        /// </summary>
        [HttpPost("header-configuration")]
        public async Task<IActionResult> CreateHeader([FromBody] CreateHeaderDTO config)
        {
            return Ok(await _mediator.Send(new CreateHeaderCommand(config)));
            //return Ok(result);
        }

        /// <summary>
        /// Get All Header-Configuration Server Side Pagination.
        /// </summary>
        // ================= GET HEADER BY FILTER ==================
        [HttpPost("header-configurations")]
        public async Task<IActionResult> GetHeaderConfiguration([FromBody] Request request)
        {
            var response = await _mediator.Send(new GetHeaderConfigurationQuery(request));
            return Ok(response);
        }

        /// <summary>
        /// Updates Header-Configuration by ID.
        /// </summary>
        [HttpPut("header-configurations")]
        public async Task<IActionResult> UpdateHeader([FromBody] UpdateHeaderDTO config)
        {
            return Ok(await _mediator.Send(new UpdateHeaderCommand(config)));
        }

        /// <summary>
        /// Get File Columns
        /// </summary>

        #region Now Not Use

        [HttpPost("file-columns")]
        public async Task<IActionResult> GetFileColumns([FromBody] FileColumnsRequest request)
        {
            var result = await _mediator.Send(new GetFileColumnsQuery(request));

            return Ok(result.Result);
        }

        #endregion Now Not Use

        /// <summary>
        /// Create For Detail
        /// </summary>
        [HttpPost("detail-configuration")]
        public async Task<IActionResult> Create([FromBody] CreateDetailDTO detailConfig)
        {
          var result  = await _mediator.Send(new CreateDetailConfigurationCommand(detailConfig));
            return Ok(result);
        }

        /// <summary>
        /// Update For Detail
        /// </summary>
        [HttpPut("detail-configurations")]
        public async Task<IActionResult> Update([FromBody] CreateDetailDTO detailConfig)
        {
            var id = await _mediator.Send(new UpdateDetailConfigurationCommand(detailConfig));

            return Ok(id);
        }

        /// <summary>
        /// Get All Detail Server Side Pagination
        /// </summary>
        [HttpPost("detail-configurations/{headerId}")]
        public async Task<IActionResult> GetDetailConfigurations([FromBody] Request request, int headerId)
        {
            var result = await _mediator.Send(new GetDetailConfigurationsQuery(request, headerId));
            return Ok(result);
        }

        // ================= SAVE SETTINGS ==================

        #endregion POST

        #region DELETE

        // ================= DELETE ==================
        /// <summary>
        /// Delete By Id
        /// </summary>
        [HttpDelete("header-configurations/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteHeaderCommand(id));
            return Ok(result);
        }

        /// <summary>
        /// Delete For Detail
        /// </summary>

        [HttpDelete("detail-configuration/{id}")]
        public async Task<IActionResult> DeleteDetail(int id)
        {
            var result = await _mediator.Send(new DeleteDetailConfigurationCommand(id));
            return Ok();
        }

        /// <summary>
        /// Delete By HeaderId
        /// </summary>
        [HttpDelete("detail-configurations/{headerId}")]
        public async Task<IActionResult> DeleteByHeaderId(int headerId)
        {
            var result = await _mediator.Send(new DeleteDetailConfigurationsByHeaderIdCommand(headerId));
            return Ok(result);
        }

        #endregion DELETE
    }
}