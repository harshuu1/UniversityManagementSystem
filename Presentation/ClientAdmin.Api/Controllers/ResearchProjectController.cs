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
using Entities.Models.ResearchProject;
using BusinessRule.ResearchProject;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.ResearchProject.Queries;
using Application.Modules.ResearchProject.Commands;
using DTOs.ResearchProject;
using DTOs.ResearchProject.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing ResearchProject operations
    /// </summary>
    [Route("researchprojects")]
    [ApiController]
    public class ResearchProjectController(IResearchProject context, ResearchProjectRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IResearchProject _context = context;
        private readonly ResearchProjectRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all ResearchProject records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllResearchProjectsQuery()));
        }

        /// <summary>
        /// Gets ResearchProject by ID
        /// </summary>
        /// <param name="id">The ID of the ResearchProject to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetResearchProjectById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetResearchProjectByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific researchproject by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetResearchProjectReferences(Int32 id)
        {
          var references = (await _context.GetResearchProjectReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered ResearchProject data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetResearchProject([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetResearchProjectQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered ResearchProjectListProfile data
        /// </summary>
        [HttpPost("researchprojectlistprofile")]
        public async Task<IActionResult> GetResearchProjectListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetResearchProjectListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new ResearchProject
        /// </summary>
        [HttpPost("/researchproject")]
        public async Task<IActionResult> CreateResearchProject([FromBody] ResearchProjectModel researchproject)
        {
            return Ok(await _mediator.Send(new CreateResearchProjectCommand(researchproject)));
        }

        /// <summary>
        /// Updates a ResearchProject
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateResearchProject([FromBody] ResearchProjectModel researchproject)
        {
            return Ok(await _mediator.Send(new UpdateResearchProjectCommand(researchproject)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a ResearchProject by ID
        /// </summary>
        /// <param name="id">ResearchProject ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteResearchProjectCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates ResearchProject for ResearchProjectForm form
        /// </summary>
        [HttpPost("/forms/researchprojectform")]
        public async Task<CreationResponseModel<Int32>> CreateResearchProjectForm([FromBody] ResearchProjectCardViewProfileDTO researchproject)
        {

            return await _mediator.Send(new CreateResearchProjectFormCommand(researchproject));
        }

        /// <summary>
        /// Updates ResearchProject for ResearchProjectForm form
        /// </summary>
        [HttpPut("/forms/researchprojectform")]
        public async Task<CreationResponseModel<Int32>> UpdateResearchProjectForm([FromBody] ResearchProjectCardViewProfileDTO researchproject)
        {

            return await _mediator.Send(new UpdateResearchProjectFormCommand(researchproject));
        }

        #endregion


    }
}
