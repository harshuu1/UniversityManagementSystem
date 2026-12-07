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
using Entities.Models.ExamRegistration;
using BusinessRule.ExamRegistration;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.ExamRegistration.Queries;
using Application.Modules.ExamRegistration.Commands;
using DTOs.ExamRegistration;
using DTOs.ExamRegistration.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing ExamRegistration operations
    /// </summary>
    [Route("examregistrations")]
    [ApiController]
    public class ExamRegistrationController(IExamRegistration context, ExamRegistrationRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IExamRegistration _context = context;
        private readonly ExamRegistrationRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all ExamRegistration records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllExamRegistrationsQuery()));
        }

        /// <summary>
        /// Gets ExamRegistration by ID
        /// </summary>
        /// <param name="id">The ID of the ExamRegistration to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetExamRegistrationById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetExamRegistrationByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific examregistration by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetExamRegistrationReferences(Int32 id)
        {
          var references = (await _context.GetExamRegistrationReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered ExamRegistration data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetExamRegistration([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetExamRegistrationQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered ExamRegistrationListProfile data
        /// </summary>
        [HttpPost("examregistrationlistprofile")]
        public async Task<IActionResult> GetExamRegistrationListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetExamRegistrationListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new ExamRegistration
        /// </summary>
        [HttpPost("/examregistration")]
        public async Task<IActionResult> CreateExamRegistration([FromBody] ExamRegistrationModel examregistration)
        {
            return Ok(await _mediator.Send(new CreateExamRegistrationCommand(examregistration)));
        }

        /// <summary>
        /// Updates a ExamRegistration
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateExamRegistration([FromBody] ExamRegistrationModel examregistration)
        {
            return Ok(await _mediator.Send(new UpdateExamRegistrationCommand(examregistration)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a ExamRegistration by ID
        /// </summary>
        /// <param name="id">ExamRegistration ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteExamRegistrationCommand(id));
        }

        #endregion 

        #region Lazy Load and Parent-Child Methods
        [HttpGet("roomvenue/by-plantid/{id}")]
        public async Task<IActionResult> GetRoomVenueByPlantId(Int32 id)
        {
            return Ok(await _mediator.Send(new GetRoomVenueByPlantIdQuery(id)));
        }

        #endregion
        #region Form Methods

        /// <summary>
        /// Creates ExamRegistration for ExamRegistrationForm form
        /// </summary>
        [HttpPost("/forms/examregistrationform")]
        public async Task<CreationResponseModel<Int32>> CreateExamRegistrationForm([FromBody] ExamRegistrationCardViewProfileDTO examregistration)
        {

            return await _mediator.Send(new CreateExamRegistrationFormCommand(examregistration));
        }

        /// <summary>
        /// Updates ExamRegistration for ExamRegistrationForm form
        /// </summary>
        [HttpPut("/forms/examregistrationform")]
        public async Task<CreationResponseModel<Int32>> UpdateExamRegistrationForm([FromBody] ExamRegistrationCardViewProfileDTO examregistration)
        {

            return await _mediator.Send(new UpdateExamRegistrationFormCommand(examregistration));
        }

        #endregion


    }
}
