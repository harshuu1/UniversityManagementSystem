using DTOs.Report;
using Entities.Models.Request;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Application.Modules.Report.Commands.ReportCommands;
using static Application.Modules.Report.Queries.ReportQueries;

namespace ClientAdmin.Api.Controllers
{
    [Route("reports")]
    [ApiController]
    public class ReportController(ISender sender, IWebHostEnvironment env) : ControllerBase
    {
        #region MEMBER VARIABLES

        private readonly ISender _sender = sender;
        private readonly IWebHostEnvironment _env = env;

        #endregion

        #region GET
        /// <summary>
        /// Get All Reports By ReportType
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllReports([FromQuery] bool? flag = false)
        {
            return Ok(await _sender.Send(new GetAllReportsQuery(flag)));
        }
        /// <summary>
        /// Get Report By ReportId
        /// </summary>
        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetReportById(int id)
        {
            var report = await _sender.Send(new GetReportByIdQuery(id));
        
            return Ok(report);
        }
        #endregion

        #region POST & PUT
        /// <summary>
        /// Get All Reports Server Side Pagination.
        /// </summary>
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> GetReportsByFilter([FromBody] Request request)
        {
            return Ok(await _sender.Send(new GetReportsByFilterQuery(request)));
        }
        /// <summary>
        /// Creates a new Report.
        /// </summary>
        [HttpPost("/report")]
        public async Task<IActionResult> CreateReport([FromForm] ReportDto report)
        {
            var command = new CreateReportCommand(report, Request);
            var result = await _sender.Send(command);
            
            if (report.FormFile != null)
            {
                await _sender.Send(new UploadReportToMicroservicesCommand(report.FormFile, report.FileName ?? report.FormFile.FileName));
            }
            
            return Ok(result);
        }

        /// <summary>
        /// Updates an existing Report.
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateReport([FromForm] ReportDto report)
        {
            var result = await _sender.Send(new UpdateReportCommand(report));
            
            if (report.FormFile != null)
            {
                await _sender.Send(new UploadReportToMicroservicesCommand(report.FormFile, report.FileName ?? report.FormFile.FileName));
            }
            
            return Ok(result);
        }


        #endregion

        #region DELETE 
        /// <summary>
        /// Deletes an existing Report.
        /// </summary>
        /// <param name="id">The unique ID of the Report to delete.</param>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReport(int id)
        {
            return Ok(await _sender.Send(new DeleteReportCommand(id)));
        }

        #endregion
    }
}
