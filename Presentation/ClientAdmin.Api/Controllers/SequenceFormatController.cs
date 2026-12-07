using Application.Modules.SequenceFormat.Commands;
using Application.Modules.SequenceFormat.Handler;
using DTOs.SequenceFormat;
using Entities.Models.Request;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.SequenceFormat.Commands.SequenceFormatCommands;
using static Application.Modules.SequenceFormat.Queries.SequenceFormatQueries;

namespace ClientAdmin.Api.Controllers
{
    [Authorize]
    [Route("/sequence-formats")]
    [ApiController]
    public class SequenceFormatController(IMediator Sender) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IMediator _mediator = Sender;

        #endregion

        #region GET

        /// <summary>
        /// Get All SequenceFormat.
        /// </summary>
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            // Assuming a GetAllQuery exists; if not, call repository via a service
            var query = new GetAllSequenceFormatsQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        /// <summary>
        /// Gets SequenceFormat by ID.
        /// </summary>
        /// <param name="id"></param>
        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _mediator.Send(new GetSequenceFormatByIdQuery(id)));
        }

        #endregion

        #region POST & PUT
        /// <summary>
        ///  Get All SequenceFormat Server Side Pagination.
        /// </summary>
        /// <param name="request"></param>
        [HttpPost()]
        public async Task<IActionResult> Get([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetSequenceFormatsByRequestQuery(request)));
        }
        /// <summary>
        /// Creates a new SequenceFormat.
        /// </summary>
        /// <param name="model"></param>
        [HttpPost("/sequence-format")]
        public async Task<IActionResult> Create([FromBody] SequenceFormatDTO model)
        {
            return Ok(await _mediator.Send(new CreateSequenceFormatCommand(model)));
        }
        
        /// <summary>
        ///  Updates an SequenceFormat by ID.
        /// </summary>

        /// <param name="model"></param>
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] SequenceFormatDTO model)
        {
            return Ok(await _mediator.Send(new UpdateSequenceFormatCommand(model.Id, model)));
        }


        #endregion

        #region DELETE
        /// <summary>
        /// Deletes an SequenceFormat by ID.
        /// </summary>
        /// <param name="id">The unique ID of the SequenceFormat to delete.</param>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            return Ok(await _mediator.Send(new DeleteSequenceFormatCommand(id)));
        }

        //public async Task Get(int v)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
#endregion