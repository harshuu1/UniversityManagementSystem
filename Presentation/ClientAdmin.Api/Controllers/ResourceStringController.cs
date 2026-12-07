using DTOs.ResourceString;
using Entities.Models.Request;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Application.Modules.ResourceString.Commands.ResourceStringCommands;
using static Application.Modules.ResourceString.Queries.ResourceStringQueries;

namespace ClientAdmin.Api.Controllers
{
    [Authorize]
    [Route("resourceString")]
    [ApiController]
    public class ResourceStringController(ISender sender) : ControllerBase
    {
        #region MEMBER VARIABLES
        private readonly ISender _sender = sender;
        #endregion

        #region GET

        /// <summary>
        /// Retrieves all Resource Strings
        /// </summary>
        [HttpGet("/resource-strings")]
        [HttpGet("/ResourceStrings")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _sender.Send(new GetAllResourceStringsQuery()));
        }

        /// <summary>
        /// Gets ResourceString by ID.
        /// </summary>
        [AllowAnonymous]
        [HttpGet("/resource-strings/{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var data = await _sender.Send(new GetResourceStringByIdQuery(id));
            return Ok(data);
        }



        /// <summary>
        /// Pagination / Filtering
        /// </summary>
        [HttpPost("/resource-strings")]
        public async Task<IActionResult> GetAllField(Request request, int languageId = 0)
        {
            return Ok(await _sender.Send(new GetAllFieldQuery(request, languageId)));

        }

        /// <summary>
        /// Gets ResourceType dropdown.
        /// </summary>
        [AllowAnonymous]
        [HttpGet("/resource-string-types")]
        public async Task<IActionResult> GetTypes()
        {
            return Ok(await _sender.Send(new GetResourceTypeDropdownQuery()));
        }


        /// <summary>
        /// Gets language dropdown
        /// </summary>
        [AllowAnonymous]
        [HttpGet("/resource-strings/languages")]
        public async Task<IActionResult> GetLanguage()
        {
            return Ok(await _sender.Send(new GetLanguageDropdownQuery()));
        }


        #endregion

        #region POST & PUT

        /// <summary>
        /// Creates ResourceString
        /// </summary>
        [HttpPost("/resource-string")]
        public async Task<IActionResult> Create([FromBody] ResourceStringDto model)
        {
            return Ok(await _sender.Send(new CreateResourceStringCommand(model)));
        }

        /// <summary>
        /// Update Resourstring.
        /// </summary>
        
        /// <param name="model"> The Unique model Of The Resourcestring</param>
        [HttpPut("/resource-strings")]
        public async Task<IActionResult> Update([FromBody] ResourceStringDto model)
        {
            return Ok(await _sender.Send(new UpdateResourceStringCommand(model)));


        }
        /// <summary>
        /// Import Excel / CSV
        /// </summary>
        [HttpPost("/resource-strings/import")]
        public async Task<IActionResult> Import(IFormFile file)
        {
            return Ok(await _sender.Send(new ImportResourceStringCommand(file)));
        }
       

        #endregion

        #region DELETE


        /// <summary>
        /// Delete Resourcstring
        /// </summary>
        /// <param name="id">The Unique Id Of The Resourcestring</param>
        [HttpDelete("/resource-strings/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            return Ok (await _sender.Send(new DeleteResourceStringCommand(id)));
          
        }

        #endregion
    }
}

