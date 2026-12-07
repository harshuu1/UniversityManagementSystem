using Application.Modules.DynamicQuery.Queries;
using Entities.Models.DynamicQuery;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ClientAdmin.Api.Controllers
{
    [Route("dynamic-queries")]
    [ApiController]
    public class DynamicQueryController(ISender sender) : ControllerBase
    {

        #region MEMBER VARIABLES

        private readonly ISender _sender = sender;

        #endregion MEMBER VARIABLES

        #region GET

        /// <summary>
        /// Executes a dynamic SQL query and returns the total number of rows.
        /// </summary>
        [HttpPost("counts")]
        public async Task<IActionResult> GetQueryCount([FromBody] DynamicQueryModel request)
        {
            return Ok(await _sender.Send(new DynamicQueryQueries(request)));
        }

        #endregion GET

    }
}

