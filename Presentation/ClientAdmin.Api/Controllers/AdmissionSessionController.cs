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
using Entities.Models.AdmissionSession;
using BusinessRule.AdmissionSession;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.AdmissionSession.Queries;
using Application.Modules.AdmissionSession.Commands;
using DTOs.AdmissionSession;
using DTOs.AdmissionSession.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing AdmissionSession operations
    /// </summary>
    [Route("admissionsessions")]
    [ApiController]
    public class AdmissionSessionController(IAdmissionSession context, AdmissionSessionRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IAdmissionSession _context = context;
        private readonly AdmissionSessionRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all AdmissionSession records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllAdmissionSessionsQuery()));
        }

        /// <summary>
        /// Gets AdmissionSession by ID
        /// </summary>
        /// <param name="id">The ID of the AdmissionSession to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAdmissionSessionById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetAdmissionSessionByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific admissionsession by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetAdmissionSessionReferences(Int32 id)
        {
          var references = (await _context.GetAdmissionSessionReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered AdmissionSession data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetAdmissionSession([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetAdmissionSessionQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered AdmissionSessionListProfile data
        /// </summary>
        [HttpPost("admissionsessionlistprofile")]
        public async Task<IActionResult> GetAdmissionSessionListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetAdmissionSessionListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new AdmissionSession
        /// </summary>
        [HttpPost("/admissionsession")]
        public async Task<IActionResult> CreateAdmissionSession([FromBody] AdmissionSessionModel admissionsession)
        {
            return Ok(await _mediator.Send(new CreateAdmissionSessionCommand(admissionsession)));
        }

        /// <summary>
        /// Updates a AdmissionSession
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateAdmissionSession([FromBody] AdmissionSessionModel admissionsession)
        {
            return Ok(await _mediator.Send(new UpdateAdmissionSessionCommand(admissionsession)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a AdmissionSession by ID
        /// </summary>
        /// <param name="id">AdmissionSession ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteAdmissionSessionCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates AdmissionSession for AdmissionSessionForm form
        /// </summary>
        [HttpPost("/forms/admissionsessionform")]
        public async Task<CreationResponseModel<Int32>> CreateAdmissionSessionForm([FromBody] AdmissionSessionCardViewProfileDTO admissionsession)
        {

            return await _mediator.Send(new CreateAdmissionSessionFormCommand(admissionsession));
        }

        /// <summary>
        /// Updates AdmissionSession for AdmissionSessionForm form
        /// </summary>
        [HttpPut("/forms/admissionsessionform")]
        public async Task<CreationResponseModel<Int32>> UpdateAdmissionSessionForm([FromBody] AdmissionSessionCardViewProfileDTO admissionsession)
        {

            return await _mediator.Send(new UpdateAdmissionSessionFormCommand(admissionsession));
        }

        #endregion


    }
}
