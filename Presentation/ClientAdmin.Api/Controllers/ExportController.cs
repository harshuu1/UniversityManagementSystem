using MediatR;
using Microsoft.AspNetCore.Mvc;
using static Application.Modules.Export.Queries.ExportAppUserQueries;

namespace ClientAdmin.Api.Controllers
{
    [Route("export")]
    [ApiController]
    public class ExportController(ISender _sender) : ControllerBase
    {
        #region GET 
        /// <summary>
        /// Exports application users to an Excel file.
        /// </summary>
        [HttpGet("app-users")]
        public async Task<IActionResult> ExportAppUsersToExcel()
        {
            return await _sender.Send(new ExportAppUserQuery());
        }
        #endregion
    }
}