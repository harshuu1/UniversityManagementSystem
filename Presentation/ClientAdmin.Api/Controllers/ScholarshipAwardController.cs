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
using Entities.Models.ScholarshipAward;
using BusinessRule.ScholarshipAward;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.ScholarshipAward.Queries;
using Application.Modules.ScholarshipAward.Commands;
using DTOs.ScholarshipAward;
using DTOs.ScholarshipAward.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing ScholarshipAward operations
    /// </summary>
    [Route("scholarshipawards")]
    [ApiController]
    public class ScholarshipAwardController(IScholarshipAward context, ScholarshipAwardRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IScholarshipAward _context = context;
        private readonly ScholarshipAwardRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all ScholarshipAward records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllScholarshipAwardsQuery()));
        }

        /// <summary>
        /// Gets ScholarshipAward by ID
        /// </summary>
        /// <param name="id">The ID of the ScholarshipAward to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetScholarshipAwardById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetScholarshipAwardByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific scholarshipaward by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetScholarshipAwardReferences(Int32 id)
        {
          var references = (await _context.GetScholarshipAwardReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered ScholarshipAward data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetScholarshipAward([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetScholarshipAwardQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered ScholarshipAwardListProfile data
        /// </summary>
        [HttpPost("scholarshipawardlistprofile")]
        public async Task<IActionResult> GetScholarshipAwardListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetScholarshipAwardListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new ScholarshipAward
        /// </summary>
        [HttpPost("/scholarshipaward")]
        public async Task<IActionResult> CreateScholarshipAward([FromBody] ScholarshipAwardModel scholarshipaward)
        {
            return Ok(await _mediator.Send(new CreateScholarshipAwardCommand(scholarshipaward)));
        }

        /// <summary>
        /// Updates a ScholarshipAward
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateScholarshipAward([FromBody] ScholarshipAwardModel scholarshipaward)
        {
            return Ok(await _mediator.Send(new UpdateScholarshipAwardCommand(scholarshipaward)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a ScholarshipAward by ID
        /// </summary>
        /// <param name="id">ScholarshipAward ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteScholarshipAwardCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates ScholarshipAward for ScholarshipAwardForm form
        /// </summary>
        [HttpPost("/forms/scholarshipawardform")]
        public async Task<CreationResponseModel<Int32>> CreateScholarshipAwardForm([FromBody] ScholarshipAwardCardViewProfileDTO scholarshipaward)
        {

            return await _mediator.Send(new CreateScholarshipAwardFormCommand(scholarshipaward));
        }

        /// <summary>
        /// Updates ScholarshipAward for ScholarshipAwardForm form
        /// </summary>
        [HttpPut("/forms/scholarshipawardform")]
        public async Task<CreationResponseModel<Int32>> UpdateScholarshipAwardForm([FromBody] ScholarshipAwardCardViewProfileDTO scholarshipaward)
        {

            return await _mediator.Send(new UpdateScholarshipAwardFormCommand(scholarshipaward));
        }

        #endregion


    }
}
