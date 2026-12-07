using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Application.Modules.PredefinedQuery.Queries.PredefinedQueryQueries;

namespace ClientAdmin.Api.Controllers
{
    [ApiController]
    [Route("/query-types")]
    [Authorize]


    public class QueryTypeController(ISender sender) : ControllerBase
    {
        #region MEMBER VARIABLES

        private readonly ISender _sender = sender;

        #endregion

        #region GET

    /// <summary>
    /// Retrieves the list of all available predefined query types used for query configuration.
    /// </summary>
    
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _sender.Send(new GetAllQueryTypesQuery()));
        }

        #endregion
    }
}
