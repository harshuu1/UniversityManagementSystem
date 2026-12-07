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
using Entities.Models.LmsAssignmentSubmission;
using BusinessRule.LmsAssignmentSubmission;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.LmsAssignmentSubmission.Queries;
using Application.Modules.LmsAssignmentSubmission.Commands;
using DTOs.LmsAssignmentSubmission;
using DTOs.LmsAssignmentSubmission.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing LmsAssignmentSubmission operations
    /// </summary>
    [Route("lmsassignmentsubmissions")]
    [ApiController]
    public class LmsAssignmentSubmissionController(ILmsAssignmentSubmission context, LmsAssignmentSubmissionRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly ILmsAssignmentSubmission _context = context;
        private readonly LmsAssignmentSubmissionRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all LmsAssignmentSubmission records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllLmsAssignmentSubmissionsQuery()));
        }

        /// <summary>
        /// Gets LmsAssignmentSubmission by ID
        /// </summary>
        /// <param name="id">The ID of the LmsAssignmentSubmission to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetLmsAssignmentSubmissionById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetLmsAssignmentSubmissionByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific lmsassignmentsubmission by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetLmsAssignmentSubmissionReferences(Int32 id)
        {
          var references = (await _context.GetLmsAssignmentSubmissionReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered LmsAssignmentSubmission data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetLmsAssignmentSubmission([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetLmsAssignmentSubmissionQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered LmsAssignmentSubmissionListProfile data
        /// </summary>
        [HttpPost("lmsassignmentsubmissionlistprofile")]
        public async Task<IActionResult> GetLmsAssignmentSubmissionListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetLmsAssignmentSubmissionListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new LmsAssignmentSubmission
        /// </summary>
        [HttpPost("/lmsassignmentsubmission")]
        public async Task<IActionResult> CreateLmsAssignmentSubmission([FromBody] LmsAssignmentSubmissionModel lmsassignmentsubmission)
        {
            return Ok(await _mediator.Send(new CreateLmsAssignmentSubmissionCommand(lmsassignmentsubmission)));
        }

        /// <summary>
        /// Updates a LmsAssignmentSubmission
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateLmsAssignmentSubmission([FromBody] LmsAssignmentSubmissionModel lmsassignmentsubmission)
        {
            return Ok(await _mediator.Send(new UpdateLmsAssignmentSubmissionCommand(lmsassignmentsubmission)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a LmsAssignmentSubmission by ID
        /// </summary>
        /// <param name="id">LmsAssignmentSubmission ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteLmsAssignmentSubmissionCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates LmsAssignmentSubmission for LmsAssignmentSubmissionForm form
        /// </summary>
        [HttpPost("/forms/lmsassignmentsubmissionform")]
        public async Task<CreationResponseModel<Int32>> CreateLmsAssignmentSubmissionForm([FromBody] LmsAssignmentSubmissionCardViewProfileDTO lmsassignmentsubmission)
        {

            return await _mediator.Send(new CreateLmsAssignmentSubmissionFormCommand(lmsassignmentsubmission));
        }

        /// <summary>
        /// Updates LmsAssignmentSubmission for LmsAssignmentSubmissionForm form
        /// </summary>
        [HttpPut("/forms/lmsassignmentsubmissionform")]
        public async Task<CreationResponseModel<Int32>> UpdateLmsAssignmentSubmissionForm([FromBody] LmsAssignmentSubmissionCardViewProfileDTO lmsassignmentsubmission)
        {

            return await _mediator.Send(new UpdateLmsAssignmentSubmissionFormCommand(lmsassignmentsubmission));
        }

        #endregion


    }
}
