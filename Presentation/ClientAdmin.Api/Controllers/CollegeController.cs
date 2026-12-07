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
using Entities.Models.College;
using BusinessRule.College;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.College.Queries;
using Application.Modules.College.Commands;
using DTOs.College;
using DTOs.College.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing College operations
    /// </summary>
    [Route("colleges")]
    [ApiController]
    public class CollegeController(ICollege context, CollegeRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly ICollege _context = context;
        private readonly CollegeRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all College records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllCollegesQuery()));
        }

        /// <summary>
        /// Gets College by ID
        /// </summary>
        /// <param name="id">The ID of the College to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCollegeById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetCollegeByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific college by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetCollegeReferences(Int32 id)
        {
          var references = (await _context.GetCollegeReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered College data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetCollege([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetCollegeQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered CollegeListProfile data
        /// </summary>
        [HttpPost("collegelistprofile")]
        public async Task<IActionResult> GetCollegeListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetCollegeListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new College
        /// </summary>
        [HttpPost("/college")]
        public async Task<IActionResult> CreateCollege([FromBody] CollegeModel college)
        {
            return Ok(await _mediator.Send(new CreateCollegeCommand(college)));
        }

        /// <summary>
        /// Updates a College
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateCollege([FromBody] CollegeModel college)
        {
            return Ok(await _mediator.Send(new UpdateCollegeCommand(college)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a College by ID
        /// </summary>
        /// <param name="id">College ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteCollegeCommand(id));
        }

        #endregion 

        #region Lazy Load and Parent-Child Methods
        [HttpGet("campus/by-universityid/{id}")]
        public async Task<IActionResult> GetCampusByUniversityId(Int32 id)
        {
            return Ok(await _mediator.Send(new GetCampusByUniversityIdQuery(id)));
        }

        #endregion
        #region Form Methods

        /// <summary>
        /// Creates College for CollegeForm form
        /// </summary>
        [HttpPost("/forms/collegeform")]
        public async Task<CreationResponseModel<Int32>> CreateCollegeForm([FromBody] CollegeCardViewProfileDTO college)
        {

            return await _mediator.Send(new CreateCollegeFormCommand(college));
        }

        /// <summary>
        /// Updates College for CollegeForm form
        /// </summary>
        [HttpPut("/forms/collegeform")]
        public async Task<CreationResponseModel<Int32>> UpdateCollegeForm([FromBody] CollegeCardViewProfileDTO college)
        {

            return await _mediator.Send(new UpdateCollegeFormCommand(college));
        }

        #endregion


    }
}
