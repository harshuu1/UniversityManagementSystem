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
using Entities.Models.ScholarshipScheme;
using BusinessRule.ScholarshipScheme;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.ScholarshipScheme.Queries;
using Application.Modules.ScholarshipScheme.Commands;
using DTOs.ScholarshipScheme;
using DTOs.ScholarshipScheme.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing ScholarshipScheme operations
    /// </summary>
    [Route("scholarshipschemes")]
    [ApiController]
    public class ScholarshipSchemeController(IScholarshipScheme context, ScholarshipSchemeRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IScholarshipScheme _context = context;
        private readonly ScholarshipSchemeRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all ScholarshipScheme records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllScholarshipSchemesQuery()));
        }

        /// <summary>
        /// Gets ScholarshipScheme by ID
        /// </summary>
        /// <param name="id">The ID of the ScholarshipScheme to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetScholarshipSchemeById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetScholarshipSchemeByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific scholarshipscheme by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetScholarshipSchemeReferences(Int32 id)
        {
          var references = (await _context.GetScholarshipSchemeReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered ScholarshipScheme data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetScholarshipScheme([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetScholarshipSchemeQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered ScholarshipSchemeListProfile data
        /// </summary>
        [HttpPost("scholarshipschemelistprofile")]
        public async Task<IActionResult> GetScholarshipSchemeListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetScholarshipSchemeListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new ScholarshipScheme
        /// </summary>
        [HttpPost("/scholarshipscheme")]
        public async Task<IActionResult> CreateScholarshipScheme([FromBody] ScholarshipSchemeModel scholarshipscheme)
        {
            return Ok(await _mediator.Send(new CreateScholarshipSchemeCommand(scholarshipscheme)));
        }

        /// <summary>
        /// Updates a ScholarshipScheme
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateScholarshipScheme([FromBody] ScholarshipSchemeModel scholarshipscheme)
        {
            return Ok(await _mediator.Send(new UpdateScholarshipSchemeCommand(scholarshipscheme)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a ScholarshipScheme by ID
        /// </summary>
        /// <param name="id">ScholarshipScheme ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteScholarshipSchemeCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates ScholarshipScheme for ScholarshipSchemeForm form
        /// </summary>
        [HttpPost("/forms/scholarshipschemeform")]
        public async Task<CreationResponseModel<Int32>> CreateScholarshipSchemeForm([FromBody] ScholarshipSchemeCardViewProfileDTO scholarshipscheme)
        {

            return await _mediator.Send(new CreateScholarshipSchemeFormCommand(scholarshipscheme));
        }

        /// <summary>
        /// Updates ScholarshipScheme for ScholarshipSchemeForm form
        /// </summary>
        [HttpPut("/forms/scholarshipschemeform")]
        public async Task<CreationResponseModel<Int32>> UpdateScholarshipSchemeForm([FromBody] ScholarshipSchemeCardViewProfileDTO scholarshipscheme)
        {

            return await _mediator.Send(new UpdateScholarshipSchemeFormCommand(scholarshipscheme));
        }

        #endregion


    }
}
