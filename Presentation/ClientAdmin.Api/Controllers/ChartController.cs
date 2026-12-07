using DTOs.Chart;
using Entities.Models.Request;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Application.Modules.Chart.Commands.ChartCommands;
using static Application.Modules.Chart.Queries.ChartQueries;
using static Entities.Models.Chart.ChartConfiguration;

namespace ClientAdmin.Api.Controllers
{
    [Authorize]
    [ApiController]
    public class ChartController(ISender sender) : ControllerBase
    {

        #region MEMBER VARIABLES

        private readonly ISender _sender = sender;

        #endregion

        #region GET 

        /// <summary>
        /// Retrieves all base chart definitions.
        /// </summary>
        [AllowAnonymous]
        [HttpGet("/chart-all")]
        public async Task<IActionResult> Get()
        {
            return Ok(await _sender.Send(new GetAllChartsQuery()));
        }

        /// <summary>
        /// Gets a single Chart Configuration by ID.
        /// </summary>
        /// <param name="id">The unique ID of the Chart Configuration.</param>
        [HttpGet("/chart-configurations/{id}")]
        public async Task<IActionResult> GetChartConfigurationById(int id)
        {
            return Ok(await _sender.Send(new GetChartConfigurationByIdQuery(id)));
        }

        /// <summary>
        /// Fetches available fields from a stored query using the Query ID.
        /// </summary>
        [HttpGet("/charts/extract-fields")]
        public async Task<IActionResult> GetById(int queryId)
        {
            return Ok(await _sender.Send(new GetFieldsFromQuery(queryId)));
        }

        /// <summary>
        /// Retrieves usage analytics for a specific Chart Configuration.
        /// </summary>
        /// <param name="Id">The ID of the Chart Configuration to get usage for.</param>
        [HttpGet("/charts/{Id}/usage")]
        public async Task<IActionResult> GetUsage(int Id)
        {
            return Ok(await _sender.Send(new GetChartUsageQuery(Id)));
        }

        /// <summary>
        /// Generates chart data based on the provided configuration ID.
        /// </summary>
        /// <param name="configId">The unique identifier of the chart configuration.</param>
        /// <returns>
        /// Returns the generated chart data wrapped in an <see cref="IActionResult"/>.
        /// </returns>
        [HttpGet("/charts/generate-chart")]
        public async Task<IActionResult> GenerateChart([FromQuery] int configId)
        {
            return Ok(await _sender.Send(new GenerateChartQuery(configId)));
        }

        #endregion

        #region POST & PUT 

        /// <summary>
        /// Returns chart configurations based on pagination.
        /// </summary>
        [HttpPost("/chart-configurations")]
        public async Task<IActionResult> GetPaged([FromBody] Request request)
        {
            return Ok(await _sender.Send(new GetChartConfigurationsQuery(request)));
        }

        /// <summary>
        /// Creates a new chart configuration.
        /// </summary>
        [HttpPost("/chart-configuration")]
        public async Task<int> Post([FromBody] ChartConfigurationRequestDto? request)
        {
            if (request?.Configuration is null) return 0;
            return await _sender.Send(new CreateChartConfigurationCommand(request.Configuration, request.SelectedFields ?? []));
        }

        /// <summary>
        /// Updates a chart configuration.
        /// </summary>
       
        /// <param name="request">The new values for the chart configuration.</param>
        [HttpPut("/chart-configurations")]
        public async Task<bool> Put([FromBody] ChartConfigurationRequestDto? request)
        {
            if (request?.Configuration is null) return false;
            return await _sender.Send(new UpdateChartConfigurationCommand(request.Configuration,request.SelectedFields ?? []));
        }

        #endregion

        #region DELETE 

        /// <summary>
        /// Deletes a chart configuration.
        /// </summary>
        /// <param name="id">The ID of the Chart Configuration to delete.</param>
        [HttpDelete("/chart-configurations/{id}")]
        public async Task<bool> Delete(int id)
        {
            return await _sender.Send(new DeleteChartConfigurationCommand(id));
        }

        #endregion

    }
}