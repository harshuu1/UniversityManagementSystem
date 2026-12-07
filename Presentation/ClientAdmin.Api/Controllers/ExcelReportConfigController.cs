using ClientAdmin.Models.ExcelReportConfiguration;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using static Application.Modules.ExcelReportConfig.Commands.ExcelReportConfigCommand;
using static Application.Modules.ExcelReportConfig.Queries.ExcelReportConfigQueries;

namespace ClientAdmin.Api.Controllers
{
    [Route("excel-report-configurations")]
    [ApiController]
    public class ExcelReportconfigurationsController(ISender sender, IExcelReportConfig repository) : ControllerBase
    {
        #region MEMBER VARIABLES
        private readonly ISender _sender = sender;
        private readonly IExcelReportConfig _repository = repository;
        #endregion

        #region GET

        /// <summary>
        /// Get All Excel Report Configurations
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllConfigs()
        {
            return Ok(await _sender.Send(new GetAllExcelReportConfigsQuery()));
        }

        /// <summary>
        /// Get Excel Report Configuration By Id
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetConfigById(int id)
        {
            return Ok(await _sender.Send(new GetExcelReportConfigByIdQuery(id)));
        }

        /// <summary>
        /// Get Header Queries (Dropdown)
        /// </summary>
        [HttpGet("header-queries")]
        public async Task<IActionResult> GetHeaderQueries()
        {
            return Ok(await _repository.GetHeaderQueries());
        }

        /// <summary>
        /// Get Query Fields for a specific Query Id
        /// </summary>
        [HttpGet("query-fields/{queryId}")]
        public async Task<IActionResult> GetQueryFields(int queryId)
        {
            return Ok(await _repository.GetQueryFields(queryId));
        }

        #endregion

        #region POST & PUT

        /// <summary>
        /// Create Excel Report Configuration
        /// </summary>
        [HttpPost("/excel-report-configuration")]
        public async Task<IActionResult> CreateConfig([FromBody] ExcelReportConfigDto dto)
        {
            if (dto.HeaderFields == null || !dto.HeaderFields.Any())
                return BadRequest("At least one header field is required.");

            var id = await _sender.Send(new CreateExcelReportConfigCommand(dto));
            return Ok(new { Id = id });
        }

        /// <summary>
        /// Update Excel Report Configuration
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateConfig([FromBody] ExcelReportConfigDto dto)
        {
            if (dto.Id <= 0)
                return BadRequest("Invalid Report Id.");

            if (dto.HeaderFields == null || !dto.HeaderFields.Any())
                return BadRequest("At least one header field is required.");

            var success = await _sender.Send(new UpdateExcelReportConfigCommand(dto));
            return Ok(new { Success = success });
        }

        #endregion

        #region DELETE

        /// <summary>
        /// Delete Excel Report Configuration
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteConfig(int id)
        {
            var success = await _sender.Send(new DeleteExcelReportConfigCommand(id));
            return Ok(new { Success = success });
        }

        #endregion
    }
}