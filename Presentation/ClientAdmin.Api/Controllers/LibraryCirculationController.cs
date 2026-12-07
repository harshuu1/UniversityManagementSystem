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
using Entities.Models.LibraryCirculation;
using BusinessRule.LibraryCirculation;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.LibraryCirculation.Queries;
using Application.Modules.LibraryCirculation.Commands;
using DTOs.LibraryCirculation;
using DTOs.LibraryCirculation.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing LibraryCirculation operations
    /// </summary>
    [Route("librarycirculations")]
    [ApiController]
    public class LibraryCirculationController(ILibraryCirculation context, LibraryCirculationRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly ILibraryCirculation _context = context;
        private readonly LibraryCirculationRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all LibraryCirculation records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllLibraryCirculationsQuery()));
        }

        /// <summary>
        /// Gets LibraryCirculation by ID
        /// </summary>
        /// <param name="id">The ID of the LibraryCirculation to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetLibraryCirculationById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetLibraryCirculationByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific librarycirculation by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetLibraryCirculationReferences(Int32 id)
        {
          var references = (await _context.GetLibraryCirculationReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered LibraryCirculation data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetLibraryCirculation([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetLibraryCirculationQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered LibraryCirculationListProfile data
        /// </summary>
        [HttpPost("librarycirculationlistprofile")]
        public async Task<IActionResult> GetLibraryCirculationListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetLibraryCirculationListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new LibraryCirculation
        /// </summary>
        [HttpPost("/librarycirculation")]
        public async Task<IActionResult> CreateLibraryCirculation([FromBody] LibraryCirculationModel librarycirculation)
        {
            return Ok(await _mediator.Send(new CreateLibraryCirculationCommand(librarycirculation)));
        }

        /// <summary>
        /// Updates a LibraryCirculation
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateLibraryCirculation([FromBody] LibraryCirculationModel librarycirculation)
        {
            return Ok(await _mediator.Send(new UpdateLibraryCirculationCommand(librarycirculation)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a LibraryCirculation by ID
        /// </summary>
        /// <param name="id">LibraryCirculation ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteLibraryCirculationCommand(id));
        }

        #endregion 

        #region Lazy Load and Parent-Child Methods
        [HttpGet("librarybookcopy/by-librarybookid/{id}")]
        public async Task<IActionResult> GetLibraryBookCopyByLibraryBookId(Int32 id)
        {
            return Ok(await _mediator.Send(new GetLibraryBookCopyByLibraryBookIdQuery(id)));
        }

        #endregion
        #region Form Methods

        /// <summary>
        /// Creates LibraryCirculation for LibraryCirculationForm form
        /// </summary>
        [HttpPost("/forms/librarycirculationform")]
        public async Task<CreationResponseModel<Int32>> CreateLibraryCirculationForm([FromBody] LibraryCirculationCardViewProfileDTO librarycirculation)
        {

            return await _mediator.Send(new CreateLibraryCirculationFormCommand(librarycirculation));
        }

        /// <summary>
        /// Updates LibraryCirculation for LibraryCirculationForm form
        /// </summary>
        [HttpPut("/forms/librarycirculationform")]
        public async Task<CreationResponseModel<Int32>> UpdateLibraryCirculationForm([FromBody] LibraryCirculationCardViewProfileDTO librarycirculation)
        {

            return await _mediator.Send(new UpdateLibraryCirculationFormCommand(librarycirculation));
        }

        #endregion


    }
}
