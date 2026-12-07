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
using Entities.Models.AcademicSession;
using BusinessRule.AcademicSession;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.AcademicSession.Queries;
using Application.Modules.AcademicSession.Commands;
using DTOs.AcademicSession;
using DTOs.AcademicSession.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing AcademicSession operations
    /// </summary>
    [Route("academicsessions")]
    [ApiController]
    public class AcademicSessionController(IAcademicSession context, AcademicSessionRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IAcademicSession _context = context;
        private readonly AcademicSessionRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all AcademicSession records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllAcademicSessionsQuery()));
        }

        /// <summary>
        /// Gets AcademicSession by ID
        /// </summary>
        /// <param name="id">The ID of the AcademicSession to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAcademicSessionById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetAcademicSessionByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific academicsession by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetAcademicSessionReferences(Int32 id)
        {
          var references = (await _context.GetAcademicSessionReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered AcademicSession data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetAcademicSession([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetAcademicSessionQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered AcademicSessionListProfile data
        /// </summary>
        [HttpPost("academicsessionlistprofile")]
        public async Task<IActionResult> GetAcademicSessionListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetAcademicSessionListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new AcademicSession
        /// </summary>
        [HttpPost("/academicsession")]
        public async Task<IActionResult> CreateAcademicSession([FromBody] AcademicSessionModel academicsession)
        {
            return Ok(await _mediator.Send(new CreateAcademicSessionCommand(academicsession)));
        }

        /// <summary>
        /// Updates a AcademicSession
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateAcademicSession([FromBody] AcademicSessionModel academicsession)
        {
            return Ok(await _mediator.Send(new UpdateAcademicSessionCommand(academicsession)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a AcademicSession by ID
        /// </summary>
        /// <param name="id">AcademicSession ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteAcademicSessionCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates AcademicSession for AcademicSessionForm form
        /// </summary>
        [HttpPost("/forms/academicsessionform")]
        public async Task<CreationResponseModel<Int32>> CreateAcademicSessionForm([FromBody] AcademicSessionCardViewProfileDTO academicsession)
        {

            return await _mediator.Send(new CreateAcademicSessionFormCommand(academicsession));
        }

        /// <summary>
        /// Updates AcademicSession for AcademicSessionForm form
        /// </summary>
        [HttpPut("/forms/academicsessionform")]
        public async Task<CreationResponseModel<Int32>> UpdateAcademicSessionForm([FromBody] AcademicSessionCardViewProfileDTO academicsession)
        {

            return await _mediator.Send(new UpdateAcademicSessionFormCommand(academicsession));
        }

        #endregion


    }
}
