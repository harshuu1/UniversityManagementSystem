using Entities.Models.AdmissionApplication;
using Entities.Models.Request;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DTOs.AdmissionApplicationFormDocument;
using static Application.Modules.AdmissionApplicationFormDocument.Commands.AdmissionApplicationFormDocumentCommands;
using static Application.Modules.AdmissionApplicationFormDocument.Queries.AdmissionApplicationFormDocumentQueries;

namespace ClientAdmin.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("admissionapplicationform")]
    public class AdmissionApplicationFormDocumentController(IMediator mediator) : ControllerBase
    {

        #region MEMBER VARIABLES

        private readonly IMediator _mediator = mediator;

        #endregion

        #region GET
        /// <summary>
        /// Returns paginated list of documents.
        /// </summary>
        [HttpPost("documents/{id}")]
        public async Task<IActionResult> GetAll(int id, [FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetDocumentsQuery(request, id)));
        }

        /// <summary>
        /// Gets a document by its unique ID.
        /// </summary>
        [HttpGet("documents/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _mediator.Send(new GetDocumentByIdQuery(id)));
        }
        #endregion

        #region POST & PUT

        /// <summary>
        /// Creates a new Document.
        /// </summary>
        [HttpPost("document")]
public async Task<IActionResult> Create([FromForm] AdmissionApplicationFormDocumentDTO document)
{
     return Ok(await _mediator.Send(new CreateDocumentCommand(document)));
}

        /// <summary>
        /// Updates an existing document.
        /// </summary>
        [HttpPut("documents")]
        public async Task<IActionResult> Update([FromForm] AdmissionApplicationFormDocumentDTO document)
        {
            return Ok(await _mediator.Send(new UpdateDocumentCommand(document)));
        }

        #endregion

        #region DELETE
        /// <summary>
        /// Deletes a document by its ID.
        /// </summary>
        [HttpDelete("documents/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            return Ok(await _mediator.Send(new DeleteDocumentCommand(id)));
        }
        #endregion

    }
}
