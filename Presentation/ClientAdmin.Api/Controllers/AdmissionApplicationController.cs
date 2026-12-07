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
using Entities.Models.AdmissionApplication;
using BusinessRule.AdmissionApplication;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.AdmissionApplication.Queries;
using Application.Modules.AdmissionApplication.Commands;
using DTOs.AdmissionApplication;
using DTOs.AdmissionApplication.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing AdmissionApplication operations
    /// </summary>
    [Route("admissionapplications")]
    [ApiController]
    public class AdmissionApplicationController(IAdmissionApplication context, AdmissionApplicationRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IAdmissionApplication _context = context;
        private readonly AdmissionApplicationRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all AdmissionApplication records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllAdmissionApplicationsQuery()));
        }

        /// <summary>
        /// Gets AdmissionApplication by ID
        /// </summary>
        /// <param name="id">The ID of the AdmissionApplication to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAdmissionApplicationById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetAdmissionApplicationByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific admissionapplication by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetAdmissionApplicationReferences(Int32 id)
        {
          var references = (await _context.GetAdmissionApplicationReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered AdmissionApplication data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetAdmissionApplication([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetAdmissionApplicationQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered AdmissionApplicationListProfile data
        /// </summary>
        [HttpPost("admissionapplicationlistprofile")]
        public async Task<IActionResult> GetAdmissionApplicationListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetAdmissionApplicationListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new AdmissionApplication
        /// </summary>
        [HttpPost("/admissionapplication")]
        public async Task<IActionResult> CreateAdmissionApplication([FromBody] AdmissionApplicationModel admissionapplication)
        {
            return Ok(await _mediator.Send(new CreateAdmissionApplicationCommand(admissionapplication)));
        }

        /// <summary>
        /// Updates a AdmissionApplication
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateAdmissionApplication([FromBody] AdmissionApplicationModel admissionapplication)
        {
            return Ok(await _mediator.Send(new UpdateAdmissionApplicationCommand(admissionapplication)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a AdmissionApplication by ID
        /// </summary>
        /// <param name="id">AdmissionApplication ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteAdmissionApplicationCommand(id));
        }

        #endregion 

        #region Lazy Load and Parent-Child Methods
        [HttpGet("admissionsession/by-plantid/{id}")]
        public async Task<IActionResult> GetAdmissionSessionByPlantId(Int32 id)
        {
            return Ok(await _mediator.Send(new GetAdmissionSessionByPlantIdQuery(id)));
        }

        #endregion
        #region Form Methods

        /// <summary>
        /// Creates AdmissionApplication for AdmissionApplicationForm form
        /// </summary>
        [HttpPost("/forms/admissionapplicationform")]
        public async Task<CreationResponseModel<Int32>> CreateAdmissionApplicationForm([FromBody] AdmissionApplicationCardViewProfileDTO admissionapplication)
        {

            return await _mediator.Send(new CreateAdmissionApplicationFormCommand(admissionapplication));
        }

        /// <summary>
        /// Updates AdmissionApplication for AdmissionApplicationForm form
        /// </summary>
        [HttpPut("/forms/admissionapplicationform")]
        public async Task<CreationResponseModel<Int32>> UpdateAdmissionApplicationForm([FromBody] AdmissionApplicationCardViewProfileDTO admissionapplication)
        {

            return await _mediator.Send(new UpdateAdmissionApplicationFormCommand(admissionapplication));
        }

        #endregion


    }
}
