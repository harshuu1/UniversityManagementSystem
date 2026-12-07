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
using Entities.Models.HostelBuilding;
using BusinessRule.HostelBuilding;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.HostelBuilding.Queries;
using Application.Modules.HostelBuilding.Commands;
using DTOs.HostelBuilding;
using DTOs.HostelBuilding.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing HostelBuilding operations
    /// </summary>
    [Route("hostelbuildings")]
    [ApiController]
    public class HostelBuildingController(IHostelBuilding context, HostelBuildingRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IHostelBuilding _context = context;
        private readonly HostelBuildingRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all HostelBuilding records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllHostelBuildingsQuery()));
        }

        /// <summary>
        /// Gets HostelBuilding by ID
        /// </summary>
        /// <param name="id">The ID of the HostelBuilding to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetHostelBuildingById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetHostelBuildingByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific hostelbuilding by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetHostelBuildingReferences(Int32 id)
        {
          var references = (await _context.GetHostelBuildingReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered HostelBuilding data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetHostelBuilding([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetHostelBuildingQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered HostelBuildingListProfile data
        /// </summary>
        [HttpPost("hostelbuildinglistprofile")]
        public async Task<IActionResult> GetHostelBuildingListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetHostelBuildingListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new HostelBuilding
        /// </summary>
        [HttpPost("/hostelbuilding")]
        public async Task<IActionResult> CreateHostelBuilding([FromBody] HostelBuildingModel hostelbuilding)
        {
            return Ok(await _mediator.Send(new CreateHostelBuildingCommand(hostelbuilding)));
        }

        /// <summary>
        /// Updates a HostelBuilding
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateHostelBuilding([FromBody] HostelBuildingModel hostelbuilding)
        {
            return Ok(await _mediator.Send(new UpdateHostelBuildingCommand(hostelbuilding)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a HostelBuilding by ID
        /// </summary>
        /// <param name="id">HostelBuilding ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteHostelBuildingCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates HostelBuilding for HostelBuildingForm form
        /// </summary>
        [HttpPost("/forms/hostelbuildingform")]
        public async Task<CreationResponseModel<Int32>> CreateHostelBuildingForm([FromBody] HostelBuildingCardViewProfileDTO hostelbuilding)
        {

            return await _mediator.Send(new CreateHostelBuildingFormCommand(hostelbuilding));
        }

        /// <summary>
        /// Updates HostelBuilding for HostelBuildingForm form
        /// </summary>
        [HttpPut("/forms/hostelbuildingform")]
        public async Task<CreationResponseModel<Int32>> UpdateHostelBuildingForm([FromBody] HostelBuildingCardViewProfileDTO hostelbuilding)
        {

            return await _mediator.Send(new UpdateHostelBuildingFormCommand(hostelbuilding));
        }

        #endregion


    }
}
