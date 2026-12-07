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
using Entities.Models.LibraryBook;
using BusinessRule.LibraryBook;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.LibraryBook.Queries;
using Application.Modules.LibraryBook.Commands;
using DTOs.LibraryBook;
using DTOs.LibraryBook.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing LibraryBook operations
    /// </summary>
    [Route("librarybooks")]
    [ApiController]
    public class LibraryBookController(ILibraryBook context, LibraryBookRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly ILibraryBook _context = context;
        private readonly LibraryBookRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all LibraryBook records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllLibraryBooksQuery()));
        }

        /// <summary>
        /// Gets LibraryBook by ID
        /// </summary>
        /// <param name="id">The ID of the LibraryBook to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetLibraryBookById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetLibraryBookByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific librarybook by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetLibraryBookReferences(Int32 id)
        {
          var references = (await _context.GetLibraryBookReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered LibraryBook data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetLibraryBook([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetLibraryBookQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered LibraryBookListProfile data
        /// </summary>
        [HttpPost("librarybooklistprofile")]
        public async Task<IActionResult> GetLibraryBookListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetLibraryBookListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new LibraryBook
        /// </summary>
        [HttpPost("/librarybook")]
        public async Task<IActionResult> CreateLibraryBook([FromBody] LibraryBookModel librarybook)
        {
            return Ok(await _mediator.Send(new CreateLibraryBookCommand(librarybook)));
        }

        /// <summary>
        /// Updates a LibraryBook
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateLibraryBook([FromBody] LibraryBookModel librarybook)
        {
            return Ok(await _mediator.Send(new UpdateLibraryBookCommand(librarybook)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a LibraryBook by ID
        /// </summary>
        /// <param name="id">LibraryBook ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteLibraryBookCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates LibraryBook for LibraryBookForm form
        /// </summary>
        [HttpPost("/forms/librarybookform")]
        public async Task<CreationResponseModel<Int32>> CreateLibraryBookForm([FromBody] LibraryBookCardViewProfileDTO librarybook)
        {

            return await _mediator.Send(new CreateLibraryBookFormCommand(librarybook));
        }

        /// <summary>
        /// Updates LibraryBook for LibraryBookForm form
        /// </summary>
        [HttpPut("/forms/librarybookform")]
        public async Task<CreationResponseModel<Int32>> UpdateLibraryBookForm([FromBody] LibraryBookCardViewProfileDTO librarybook)
        {

            return await _mediator.Send(new UpdateLibraryBookFormCommand(librarybook));
        }

        #endregion


    }
}
