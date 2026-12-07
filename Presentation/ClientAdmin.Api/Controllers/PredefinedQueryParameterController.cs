using DTOs.Predefiend_Query_Parameter;
using Entities.Models.PredefinedQuery;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Application.Modules.PredefinedQuery.Commands.PredefinedQueryParameterCommands;
using static Application.Modules.PredefinedQuery.Queries.PredefinedQueryParameterQueries;

namespace ClientAdmin.Api.Controllers
{
    [Route("/predefined-query-parameters")]
    [ApiController]
    [Authorize]

    public class PredefinedQueryParameterController(ISender sender) : ControllerBase
    {
        #region MEMBER VARIABLES 

        private readonly ISender _sender = sender;

        #endregion

        #region GET 

        /// <summary>
        /// Retrieves all predefined query parameters.
        /// </summary>

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _sender.Send(new GetAllParametersQuery()));
        }

        /// <summary>
        /// Retrieves parameters for a specific predefined query by Query ID.
        /// </summary>
        /// 
        [HttpGet("{queryId}/parameters")]
        public async Task<IActionResult> GetByQueryId(int queryId)
        {
             return Ok( await _sender.Send(new GetParametersByQueryIdQuery(queryId)));
        }

        /// <summary>
        /// Retrieves a predefined query parameter by its ID.
        /// </summary>

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _sender.Send(new GetParameterByIdQuery(id)));
        }

        #endregion

        #region POST & PUT  

        /// <summary>
        /// Bulk inserts or updates a predefined query along with its parameters.
        /// Also validates SQL, creates/updates query, inserts/updates parameters,
        /// and removes orphan parameters.
        /// </summary>

        [HttpPost("batch")]
        public async Task<IActionResult> BulkInsertOrUpdate([FromBody] PredefinedModel model)
        {
            return Ok(await _sender.Send(new BulkInsertOrUpdateParametersCommand(model))); 
        }

        /// <summary>
        /// Creates a new predefined query parameter.
        /// </summary>

        [HttpPost("/predefined-query-parameter")]
        public async Task<IActionResult> Create([FromBody] PredefinedQueryParameterDto model)
        {
            var id = await _sender.Send(new CreateParameterCommand(model));
            return Ok(new { id });
        }



        /// <summary>
        /// Updates an existing predefined query parameter.
        /// </summary>

        [HttpPut]
        public async Task<IActionResult> Update(int id, [FromBody] PredefinedQueryParameterDto model)
        {
            return Ok(await _sender.Send(new UpdateParameterCommand(model)));
        }

        #endregion

        #region DELETE 


        /// <summary>
        /// Deletes a predefined query parameter by its ID.
        /// </summary>

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            return Ok(await _sender.Send(new DeleteParameterCommand(id)));
        }

        #endregion

    }
}
