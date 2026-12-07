using Entities.Models.Request;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Application.Modules.EmailLogs.Queries.EmailLogsQueries;

namespace ClientAdmin.Api.Controllers
{
    [Authorize]
    [Route("emaillogs")]
    [ApiController]
    public class EmailLogsController(IMediator sender) : ControllerBase
    {
        #region MEMBER VARIABLES

        private readonly IMediator _sender = sender;

        #endregion

        #region GET
        /// <summary>
        /// Get All Email Logs
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Get([FromBody] Request request)
        {
            return Ok(await _sender.Send(
                new GetEmailLogsQuery(request)
            ));
        }

        #endregion

        #region download
        /// <summary>
        /// Download Error File By Id
        /// </summary>
        [HttpGet("download/{id}")]
        public async Task<IActionResult> DownloadErrorFile(int id)
        {
            var errorMessage = await _sender.Send(new DownloadErrorLogQuery(id));

            var bytes = System.Text.Encoding.UTF8.GetBytes(errorMessage);
            var fileName = $"ErrorLog_{id}.txt";
            var stream = new MemoryStream(bytes);

            return File(stream, "text/plain", fileName);
        }
        #endregion    
    }
}
