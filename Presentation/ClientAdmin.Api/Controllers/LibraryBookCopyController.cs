using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.Services;
using Entities.Models.LibraryBookCopy;
using BusinessRule.LibraryBookCopy;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.LibraryBookCopy.Queries;
using Application.Modules.LibraryBookCopy.Commands;
using DTOs.LibraryBookCopy;
using DTOs.LibraryBookCopy.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing LibraryBookCopy operations
    /// </summary>
    [Route("librarybookcopys")]
    [ApiController]
    public class LibraryBookCopyController(ILibraryBookCopy context, LibraryBookCopyRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly ILibraryBookCopy _context = context;
        private readonly LibraryBookCopyRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all LibraryBookCopy records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllLibraryBookCopysQuery()));
        }

        /// <summary>
        /// Gets LibraryBookCopy by ID
        /// </summary>
        /// <param name="id">The ID of the LibraryBookCopy to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetLibraryBookCopyById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetLibraryBookCopyByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific librarybookcopy by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetLibraryBookCopyReferences(Int32 id)
        {
          var references = (await _context.GetLibraryBookCopyReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered LibraryBookCopy data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetLibraryBookCopy([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetLibraryBookCopyQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered LibraryBookCopyListProfile data
        /// </summary>
        [HttpPost("librarybookcopylistprofile")]
        public async Task<IActionResult> GetLibraryBookCopyListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetLibraryBookCopyListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new LibraryBookCopy
        /// </summary>
        [HttpPost("/librarybookcopy")]
        public async Task<IActionResult> CreateLibraryBookCopy([FromBody] LibraryBookCopyModel librarybookcopy)
        {
            return Ok(await _mediator.Send(new CreateLibraryBookCopyCommand(librarybookcopy)));
        }

        /// <summary>
        /// Updates a LibraryBookCopy
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateLibraryBookCopy([FromBody] LibraryBookCopyModel librarybookcopy)
        {
            return Ok(await _mediator.Send(new UpdateLibraryBookCopyCommand(librarybookcopy)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a LibraryBookCopy by ID
        /// </summary>
        /// <param name="id">LibraryBookCopy ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteLibraryBookCopyCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates LibraryBookCopy for LibraryBookCopyForm form
        /// </summary>
        [HttpPost("/forms/librarybookcopyform")]
        public async Task<CreationResponseModel<Int32>> CreateLibraryBookCopyForm([FromBody] LibraryBookCopyCardViewProfileDTO librarybookcopy)
        {

            return await _mediator.Send(new CreateLibraryBookCopyFormCommand(librarybookcopy));
        }

        /// <summary>
        /// Updates LibraryBookCopy for LibraryBookCopyForm form
        /// </summary>
        [HttpPut("/forms/librarybookcopyform")]
        public async Task<CreationResponseModel<Int32>> UpdateLibraryBookCopyForm([FromBody] LibraryBookCopyCardViewProfileDTO librarybookcopy)
        {

            return await _mediator.Send(new UpdateLibraryBookCopyFormCommand(librarybookcopy));
        }

        #endregion


    }
}
