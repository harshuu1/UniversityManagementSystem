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
using Entities.Models.DisciplinaryCase;
using BusinessRule.DisciplinaryCase;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.DisciplinaryCase.Queries;
using Application.Modules.DisciplinaryCase.Commands;
using DTOs.DisciplinaryCase;
using DTOs.DisciplinaryCase.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing DisciplinaryCase operations
    /// </summary>
    [Route("disciplinarycases")]
    [ApiController]
    public class DisciplinaryCaseController(IDisciplinaryCase context, DisciplinaryCaseRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IDisciplinaryCase _context = context;
        private readonly DisciplinaryCaseRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all DisciplinaryCase records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllDisciplinaryCasesQuery()));
        }

        /// <summary>
        /// Gets DisciplinaryCase by ID
        /// </summary>
        /// <param name="id">The ID of the DisciplinaryCase to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDisciplinaryCaseById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetDisciplinaryCaseByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific disciplinarycase by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetDisciplinaryCaseReferences(Int32 id)
        {
          var references = (await _context.GetDisciplinaryCaseReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered DisciplinaryCase data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetDisciplinaryCase([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetDisciplinaryCaseQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered DisciplinaryCaseListProfile data
        /// </summary>
        [HttpPost("disciplinarycaselistprofile")]
        public async Task<IActionResult> GetDisciplinaryCaseListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetDisciplinaryCaseListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new DisciplinaryCase
        /// </summary>
        [HttpPost("/disciplinarycase")]
        public async Task<IActionResult> CreateDisciplinaryCase([FromBody] DisciplinaryCaseModel disciplinarycase)
        {
            return Ok(await _mediator.Send(new CreateDisciplinaryCaseCommand(disciplinarycase)));
        }

        /// <summary>
        /// Updates a DisciplinaryCase
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateDisciplinaryCase([FromBody] DisciplinaryCaseModel disciplinarycase)
        {
            return Ok(await _mediator.Send(new UpdateDisciplinaryCaseCommand(disciplinarycase)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a DisciplinaryCase by ID
        /// </summary>
        /// <param name="id">DisciplinaryCase ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteDisciplinaryCaseCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates DisciplinaryCase for DisciplinaryCaseForm form
        /// </summary>
        [HttpPost("/forms/disciplinarycaseform")]
        public async Task<CreationResponseModel<Int32>> CreateDisciplinaryCaseForm([FromBody] DisciplinaryCaseCardViewProfileDTO disciplinarycase)
        {

            return await _mediator.Send(new CreateDisciplinaryCaseFormCommand(disciplinarycase));
        }

        /// <summary>
        /// Updates DisciplinaryCase for DisciplinaryCaseForm form
        /// </summary>
        [HttpPut("/forms/disciplinarycaseform")]
        public async Task<CreationResponseModel<Int32>> UpdateDisciplinaryCaseForm([FromBody] DisciplinaryCaseCardViewProfileDTO disciplinarycase)
        {

            return await _mediator.Send(new UpdateDisciplinaryCaseFormCommand(disciplinarycase));
        }

        #endregion


    }
}
