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
using Entities.Models.University;
using BusinessRule.University;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.University.Queries;
using Application.Modules.University.Commands;
using DTOs.University;
using DTOs.University.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing University operations
    /// </summary>
    [Route("universitys")]
    [ApiController]
    public class UniversityController(IUniversity context, UniversityRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IUniversity _context = context;
        private readonly UniversityRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all University records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllUniversitysQuery()));
        }

        /// <summary>
        /// Gets University by ID
        /// </summary>
        /// <param name="id">The ID of the University to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUniversityById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetUniversityByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific university by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetUniversityReferences(Int32 id)
        {
          var references = (await _context.GetUniversityReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered University data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetUniversity([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetUniversityQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered UniversityListProfile data
        /// </summary>
        [HttpPost("universitylistprofile")]
        public async Task<IActionResult> GetUniversityListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetUniversityListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new University
        /// </summary>
        [HttpPost("/university")]
        public async Task<IActionResult> CreateUniversity([FromBody] UniversityModel university)
        {
            return Ok(await _mediator.Send(new CreateUniversityCommand(university)));
        }

        /// <summary>
        /// Updates a University
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateUniversity([FromBody] UniversityModel university)
        {
            return Ok(await _mediator.Send(new UpdateUniversityCommand(university)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a University by ID
        /// </summary>
        /// <param name="id">University ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteUniversityCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates University for UniversityForm form
        /// </summary>
        [HttpPost("/forms/universityform")]
        public async Task<CreationResponseModel<Int32>> CreateUniversityForm([FromBody] UniversityCardViewProfileDTO university)
        {

            return await _mediator.Send(new CreateUniversityFormCommand(university));
        }

        /// <summary>
        /// Updates University for UniversityForm form
        /// </summary>
        [HttpPut("/forms/universityform")]
        public async Task<CreationResponseModel<Int32>> UpdateUniversityForm([FromBody] UniversityCardViewProfileDTO university)
        {

            return await _mediator.Send(new UpdateUniversityFormCommand(university));
        }

        #endregion


    }
}
