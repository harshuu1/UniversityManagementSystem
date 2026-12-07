using DocumentFormat.OpenXml.Spreadsheet;
using DTOs.EmailTemplate;
using Entities.Models.Request;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Application.Modules.EmailTemplate.Commands.EmailTemplateCommands;
using static Application.Modules.EmailTemplate.Queries.EmailTemplateQueries;

namespace ClientAdmin.Api.Controllers
{
    [Authorize]
    [Route("email-templates")]
    [ApiController]
    public class EmailTemplateController(IMediator sender) : ControllerBase
    {

        #region MEMBER VARIABLES

        private readonly IMediator _sender = sender;

        #endregion

        #region GET

        /// <summary>
        /// Gets all EmailTemplate list.
        /// </summary>
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _sender.Send(new GetAllTemplateQuery()));
        }

        /// <summary>
        /// Retrieves filtered EmailTemplate data.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetAllByFilter([FromBody] Request request)
        {
            return Ok(await _sender.Send(new GetAllTemplateByFilterQuery(request)));
        }

        /// <summary>
        /// Gets EmailTemplate by ID.
        /// </summary>
        [HttpGet("/email-templates/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok (await _sender.Send(new GetTemplateByIdQuery(id)));
        }

        #endregion

        #region POST & PUT

        /// <summary>
        /// Creates a new EmailTemplate.
        /// </summary>
        [HttpPost("/email-template")]
        public async Task<IActionResult> Create([FromBody] EmailTemplateDTO emailTemplate)
        {
            return Ok(await _sender.Send(new CreateTemplateCommand(emailTemplate)));
        }

        /// <summary>
        /// Updates an existing EmailTemplate.
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] EmailTemplateDTO emailTemplate)
        {
            return Ok(await _sender.Send(new UpdateTemplateCommand(emailTemplate)));
        }

        /// <summary>
        /// Used before changing template type (Entity / Query).
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("usage/{id}")]
        public async Task<IActionResult> GetUsage(int id)
        {
            var count = await _sender.Send(new GetEmailTemplateUsageQuery(id));
            return Ok(count);
        }

        /// <summary>
        /// Called after user confirms type change
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("clear-mappings/{id}")]
        public async Task<IActionResult> ClearMappings(int id)
        {
            await _sender.Send(new ClearEmailTemplateMappingsCommand(id));
            return Ok();
        }   

        #endregion

        #region DELETE

        /// <summary>
        /// Deletes a EmailTemplate by ID.
        /// </summary>
        [HttpDelete("/email-templates/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            return Ok(await _sender.Send(new DeleteTemplateCommand(id)));
        }

        #endregion

    }
}
