using DTOs.Document;
using Entities.Models.Request;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Application.Modules.Document.Commands.DocumentCommands;
using static Application.Modules.Document.Queries.DocumentQueries;

namespace ClientAdmin.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("documents")]
    public class DocumentController(IMediator mediator) : ControllerBase
    {

        #region MEMBER VARIABLES

        private readonly IMediator _mediator = mediator;

        #endregion

        #region GET

        //[HttpGet("download")]
        //public async Task<IActionResult> DownloadFile(string fileName)
        //{
        //    var result = await _mediator.Send(new DownloadDocumentQuery(fileName));
        //    return result;

        //}



        /// <summary>
        /// Downloads the specified document file by its file name.
        /// </summary>
        /// <param name="fileName">The name of the file to be downloaded.</param>
        /// 
        [HttpGet("/documents/download")]
        public async Task<IActionResult> DownloadFile(string fileName)
        {
            var result = await _mediator.Send(new DownloadDocumentQuery(fileName));
            return File(result.Content, "application/octet-stream", result.FileName);
        }



        /// <summary>
        /// Gets Document by ID.
        /// </summary>
        /// <param name="id">The unique ID of the Document.</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _mediator.Send(new GetDocumentByIdQuery(id)));
        }

        #endregion

        #region POST & PUT

        /// <summary>
        /// Creates a new Document.
        /// </summary>
        [HttpPost("/document")]
        public async Task<IActionResult> Create([FromForm] DocumentDto document)
        {
            return Ok(await _mediator.Send(new CreateDocumentCommand(document)));
        }


        /// <summary>
        /// Get All Document Server Side Pagination.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetAll([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetDocumentsQuery(request)));
        }

        /// <summary>
        /// Updates an Document by ID.
        /// </summary>
        /// <param name="document"></param>
        /// 
       
        [HttpPut]
        public async Task<bool> Update([FromForm] DocumentDto document)
        {
            return await _mediator.Send(new UpdateDocumentCommand(document));
        }

        #endregion

        #region DELETE

        /// <summary>
        /// Deletes an Document by ID.
        /// </summary>
        /// <param name="id">The unique ID of the Document to delete.</param>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            return Ok(await _mediator.Send(new DeleteDocumentCommand(id)));
        }

        #endregion

    }
}
