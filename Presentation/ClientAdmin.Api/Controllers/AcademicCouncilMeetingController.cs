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
using Entities.Models.AcademicCouncilMeeting;
using BusinessRule.AcademicCouncilMeeting;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.AcademicCouncilMeeting.Queries;
using Application.Modules.AcademicCouncilMeeting.Commands;
using DTOs.AcademicCouncilMeeting;
using DTOs.AcademicCouncilMeeting.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing AcademicCouncilMeeting operations
    /// </summary>
    [Route("academiccouncilmeetings")]
    [ApiController]
    public class AcademicCouncilMeetingController(IAcademicCouncilMeeting context, AcademicCouncilMeetingRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IAcademicCouncilMeeting _context = context;
        private readonly AcademicCouncilMeetingRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all AcademicCouncilMeeting records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllAcademicCouncilMeetingsQuery()));
        }

        /// <summary>
        /// Gets AcademicCouncilMeeting by ID
        /// </summary>
        /// <param name="id">The ID of the AcademicCouncilMeeting to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAcademicCouncilMeetingById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetAcademicCouncilMeetingByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific academiccouncilmeeting by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetAcademicCouncilMeetingReferences(Int32 id)
        {
          var references = (await _context.GetAcademicCouncilMeetingReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered AcademicCouncilMeeting data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetAcademicCouncilMeeting([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetAcademicCouncilMeetingQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered AcademicCouncilMeetingListProfile data
        /// </summary>
        [HttpPost("academiccouncilmeetinglistprofile")]
        public async Task<IActionResult> GetAcademicCouncilMeetingListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetAcademicCouncilMeetingListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new AcademicCouncilMeeting
        /// </summary>
        [HttpPost("/academiccouncilmeeting")]
        public async Task<IActionResult> CreateAcademicCouncilMeeting([FromBody] AcademicCouncilMeetingModel academiccouncilmeeting)
        {
            return Ok(await _mediator.Send(new CreateAcademicCouncilMeetingCommand(academiccouncilmeeting)));
        }

        /// <summary>
        /// Updates a AcademicCouncilMeeting
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateAcademicCouncilMeeting([FromBody] AcademicCouncilMeetingModel academiccouncilmeeting)
        {
            return Ok(await _mediator.Send(new UpdateAcademicCouncilMeetingCommand(academiccouncilmeeting)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a AcademicCouncilMeeting by ID
        /// </summary>
        /// <param name="id">AcademicCouncilMeeting ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteAcademicCouncilMeetingCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates AcademicCouncilMeeting for AcademicCouncilMeetingForm form
        /// </summary>
        [HttpPost("/forms/academiccouncilmeetingform")]
        public async Task<CreationResponseModel<Int32>> CreateAcademicCouncilMeetingForm([FromBody] AcademicCouncilMeetingCardViewProfileDTO academiccouncilmeeting)
        {

            return await _mediator.Send(new CreateAcademicCouncilMeetingFormCommand(academiccouncilmeeting));
        }

        /// <summary>
        /// Updates AcademicCouncilMeeting for AcademicCouncilMeetingForm form
        /// </summary>
        [HttpPut("/forms/academiccouncilmeetingform")]
        public async Task<CreationResponseModel<Int32>> UpdateAcademicCouncilMeetingForm([FromBody] AcademicCouncilMeetingCardViewProfileDTO academiccouncilmeeting)
        {

            return await _mediator.Send(new UpdateAcademicCouncilMeetingFormCommand(academiccouncilmeeting));
        }

        #endregion


    }
}
