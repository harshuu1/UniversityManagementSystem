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
using Entities.Models.Designation;
using BusinessRule.Designation;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.Designation.Queries;
using Application.Modules.Designation.Commands;
using DTOs.Designation;
using DTOs.Designation.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing Designation operations
    /// </summary>
    [Route("designations")]
    [ApiController]
    public class DesignationController(IDesignation context, DesignationRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IDesignation _context = context;
        private readonly DesignationRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all Designation records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllDesignationsQuery()));
        }

        /// <summary>
        /// Gets Designation by ID
        /// </summary>
        /// <param name="id">The ID of the Designation to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDesignationById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetDesignationByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific designation by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetDesignationReferences(Int32 id)
        {
          var references = (await _context.GetDesignationReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered Designation data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetDesignation([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetDesignationQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered DesignationListProfile data
        /// </summary>
        [HttpPost("designationlistprofile")]
        public async Task<IActionResult> GetDesignationListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetDesignationListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new Designation
        /// </summary>
        [HttpPost("/designation")]
        public async Task<IActionResult> CreateDesignation([FromBody] DesignationModel designation)
        {
            return Ok(await _mediator.Send(new CreateDesignationCommand(designation)));
        }

        /// <summary>
        /// Updates a Designation
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateDesignation([FromBody] DesignationModel designation)
        {
            return Ok(await _mediator.Send(new UpdateDesignationCommand(designation)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a Designation by ID
        /// </summary>
        /// <param name="id">Designation ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteDesignationCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates Designation for DesignationForm form
        /// </summary>
        [HttpPost("/forms/designationform")]
        public async Task<CreationResponseModel<Int32>> CreateDesignationForm([FromBody] DesignationCardViewProfileDTO designation)
        {

            return await _mediator.Send(new CreateDesignationFormCommand(designation));
        }

        /// <summary>
        /// Updates Designation for DesignationForm form
        /// </summary>
        [HttpPut("/forms/designationform")]
        public async Task<CreationResponseModel<Int32>> UpdateDesignationForm([FromBody] DesignationCardViewProfileDTO designation)
        {

            return await _mediator.Send(new UpdateDesignationFormCommand(designation));
        }

        #endregion


    }
}
