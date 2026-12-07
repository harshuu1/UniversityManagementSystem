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
using Entities.Models.Campus;
using BusinessRule.Campus;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.Campus.Queries;
using Application.Modules.Campus.Commands;
using DTOs.Campus;
using DTOs.Campus.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing Campus operations
    /// </summary>
    [Route("campuss")]
    [ApiController]
    public class CampusController(ICampus context, CampusRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly ICampus _context = context;
        private readonly CampusRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all Campus records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllCampussQuery()));
        }

        /// <summary>
        /// Gets Campus by ID
        /// </summary>
        /// <param name="id">The ID of the Campus to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCampusById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetCampusByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific campus by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetCampusReferences(Int32 id)
        {
          var references = (await _context.GetCampusReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered Campus data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetCampus([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetCampusQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered CampusListProfile data
        /// </summary>
        [HttpPost("campuslistprofile")]
        public async Task<IActionResult> GetCampusListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetCampusListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new Campus
        /// </summary>
        [HttpPost("/campus")]
        public async Task<IActionResult> CreateCampus([FromBody] CampusModel campus)
        {
            return Ok(await _mediator.Send(new CreateCampusCommand(campus)));
        }

        /// <summary>
        /// Updates a Campus
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateCampus([FromBody] CampusModel campus)
        {
            return Ok(await _mediator.Send(new UpdateCampusCommand(campus)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a Campus by ID
        /// </summary>
        /// <param name="id">Campus ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteCampusCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates Campus for CampusForm form
        /// </summary>
        [HttpPost("/forms/campusform")]
        public async Task<CreationResponseModel<Int32>> CreateCampusForm([FromBody] CampusCardViewProfileDTO campus)
        {

            return await _mediator.Send(new CreateCampusFormCommand(campus));
        }

        /// <summary>
        /// Updates Campus for CampusForm form
        /// </summary>
        [HttpPut("/forms/campusform")]
        public async Task<CreationResponseModel<Int32>> UpdateCampusForm([FromBody] CampusCardViewProfileDTO campus)
        {

            return await _mediator.Send(new UpdateCampusFormCommand(campus));
        }

        #endregion


    }
}
